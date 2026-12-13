using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;

namespace RyzenQuietPro
{
    /// <summary>
    /// Native real-time ETW collector for per-process TCP/UDP network byte counts
    /// using the Microsoft-Windows-Kernel-Network provider (no external dependencies).
    /// </summary>
    public sealed class NetworkEtwCollector : IDisposable
    {
        private static readonly Guid KernelNetworkProviderGuid = new("7dd42a49-5329-4832-8dfd-43d979153a88");

        private const uint WNODE_FLAG_TRACED_GUID = 0x00020000;
        private const uint EVENT_TRACE_REAL_TIME_MODE = 0x00000100;
        private const uint EVENT_TRACE_CONTROL_STOP = 1;
        private const uint EVENT_CONTROL_CODE_ENABLE_PROVIDER = 1;
        private const uint PROCESS_TRACE_MODE_REAL_TIME = 0x00000100;
        private const uint PROCESS_TRACE_MODE_EVENT_RECORD = 0x10000000;
        private const ulong INVALID_TRACE_HANDLE = ulong.MaxValue;
        private const ulong KEYWORD_IPV4_IPV6 = 0x30; // KERNEL_NETWORK_KEYWORD_IPV4 (0x10) | IPV6 (0x20)
        private const byte TRACE_LEVEL_INFORMATION = 4;

        // Event IDs from Microsoft-Windows-Kernel-Network
        private const ushort EVT_TCP4_SEND = 10;
        private const ushort EVT_TCP4_RECV = 11;
        private const ushort EVT_TCP6_SEND = 26;
        private const ushort EVT_TCP6_RECV = 27;
        private const ushort EVT_UDP4_SEND = 42;
        private const ushort EVT_UDP4_RECV = 43;
        private const ushort EVT_UDP6_SEND = 58;
        private const ushort EVT_UDP6_RECV = 59;

        private readonly string _sessionName;
        private readonly object _deltaLock = new();
        private Dictionary<int, (long Rx, long Tx)> _pendingDeltas = new();

        private ulong _sessionHandle;
        private ulong _traceHandle = INVALID_TRACE_HANDLE;
        private Thread? _processThread;
        private volatile bool _running;
        private EventRecordCallbackDelegate? _eventCallbackDelegate;

        public bool IsRunning => _running;
        public uint LastError { get; private set; }
        public bool IsAccessDenied => LastError == 5;

        public NetworkEtwCollector(string sessionName = "RyzenQuietPro_NetTrace")
        {
            _sessionName = sessionName;
        }

        public bool Start()
        {
            if (_running) return true;
            LastError = 0;

            int propsSize = Marshal.SizeOf<EVENT_TRACE_PROPERTIES>() + 1024;
            IntPtr propsPtr = Marshal.AllocHGlobal(propsSize);
            try
            {
                // Stop any leftover session with the same name from a prior unclean exit
                ZeroMemory(propsPtr, propsSize);
                InitProperties(propsPtr, propsSize);
                ControlTraceW(0, _sessionName, propsPtr, EVENT_TRACE_CONTROL_STOP);

                ZeroMemory(propsPtr, propsSize);
                InitProperties(propsPtr, propsSize);

                uint startStatus = StartTraceW(out _sessionHandle, _sessionName, propsPtr);
                if (startStatus != 0)
                {
                    LastError = startStatus;
                    return false;
                }

                Guid provider = KernelNetworkProviderGuid;
                uint enableStatus = EnableTraceEx2(
                    _sessionHandle,
                    ref provider,
                    EVENT_CONTROL_CODE_ENABLE_PROVIDER,
                    TRACE_LEVEL_INFORMATION,
                    KEYWORD_IPV4_IPV6,
                    0,
                    0,
                    IntPtr.Zero);

                if (enableStatus != 0)
                {
                    LastError = enableStatus;
                    StopTraceSession();
                    return false;
                }

                _eventCallbackDelegate = OnEventRecord;
                var logfile = new EVENT_TRACE_LOGFILEW
                {
                    LoggerName = _sessionName,
                    ProcessTraceMode = PROCESS_TRACE_MODE_REAL_TIME | PROCESS_TRACE_MODE_EVENT_RECORD,
                    EventRecordCallback = Marshal.GetFunctionPointerForDelegate(_eventCallbackDelegate)
                };

                _traceHandle = OpenTraceW(ref logfile);
                if (_traceHandle == INVALID_TRACE_HANDLE)
                {
                    LastError = (uint)Marshal.GetLastWin32Error();
                    StopTraceSession();
                    return false;
                }

                _running = true;
                _processThread = new Thread(ProcessLoop)
                {
                    IsBackground = true,
                    Name = "NetworkEtwThread"
                };
                _processThread.Start();
                return true;
            }
            catch (Exception)
            {
                Stop();
                return false;
            }
            finally
            {
                Marshal.FreeHGlobal(propsPtr);
            }
        }

        private void ProcessLoop()
        {
            try
            {
                ulong[] handles = { _traceHandle };
                ProcessTrace(handles, 1, IntPtr.Zero, IntPtr.Zero);
            }
            catch
            {
                // Trace closed
            }
            finally
            {
                _running = false;
            }
        }

        private void OnEventRecord(IntPtr eventRecordPtr)
        {
            if (eventRecordPtr == IntPtr.Zero || !_running) return;

            var rec = Marshal.PtrToStructure<EVENT_RECORD>(eventRecordPtr);
            if (rec.EventHeader.ProviderId != KernelNetworkProviderGuid) return;
            if (rec.UserDataLength < 8 || rec.UserData == IntPtr.Zero) return;

            ushort id = rec.EventHeader.EventDescriptor.Id;
            bool isRecv;
            switch (id)
            {
                case EVT_TCP4_RECV:
                case EVT_TCP6_RECV:
                case EVT_UDP4_RECV:
                case EVT_UDP6_RECV:
                    isRecv = true;
                    break;
                case EVT_TCP4_SEND:
                case EVT_TCP6_SEND:
                case EVT_UDP4_SEND:
                case EVT_UDP6_SEND:
                    isRecv = false;
                    break;
                default:
                    return;
            }

            int pid = Marshal.ReadInt32(rec.UserData, 0);
            uint size = (uint)Marshal.ReadInt32(rec.UserData, 4);
            if (pid <= 0 || size == 0 || size > 16_777_216) return;

            lock (_deltaLock)
            {
                _pendingDeltas.TryGetValue(pid, out var cur);
                if (isRecv)
                    _pendingDeltas[pid] = (cur.Rx + size, cur.Tx);
                else
                    _pendingDeltas[pid] = (cur.Rx, cur.Tx + size);
            }
        }

        /// <summary>
        /// Atomically swaps out accumulated per-PID byte deltas since the last call.
        /// </summary>
        public Dictionary<int, (long Rx, long Tx)> ConsumeDeltas()
        {
            lock (_deltaLock)
            {
                if (_pendingDeltas.Count == 0)
                    return new Dictionary<int, (long Rx, long Tx)>(0);

                var result = _pendingDeltas;
                _pendingDeltas = new Dictionary<int, (long Rx, long Tx)>(result.Count);
                return result;
            }
        }

        public void Stop()
        {
            _running = false;

            if (_traceHandle != INVALID_TRACE_HANDLE)
            {
                try { CloseTrace(_traceHandle); } catch { }
                _traceHandle = INVALID_TRACE_HANDLE;
            }

            StopTraceSession();

            try
            {
                _processThread?.Join(300);
            }
            catch { }
            _processThread = null;
            _eventCallbackDelegate = null;

            lock (_deltaLock)
            {
                _pendingDeltas.Clear();
            }
        }

        private void StopTraceSession()
        {
            if (_sessionHandle == 0 && string.IsNullOrEmpty(_sessionName)) return;

            int propsSize = Marshal.SizeOf<EVENT_TRACE_PROPERTIES>() + 1024;
            IntPtr propsPtr = Marshal.AllocHGlobal(propsSize);
            try
            {
                ZeroMemory(propsPtr, propsSize);
                InitProperties(propsPtr, propsSize);
                ControlTraceW(_sessionHandle, _sessionName, propsPtr, EVENT_TRACE_CONTROL_STOP);
            }
            catch { }
            finally
            {
                Marshal.FreeHGlobal(propsPtr);
                _sessionHandle = 0;
            }
        }

        private static void InitProperties(IntPtr propsPtr, int propsSize)
        {
            var props = new EVENT_TRACE_PROPERTIES
            {
                Wnode = new WNODE_HEADER
                {
                    BufferSize = (uint)propsSize,
                    ClientContext = 1, // QPC clock resolution
                    Flags = WNODE_FLAG_TRACED_GUID
                },
                BufferSize = 64,
                MinimumBuffers = 8,
                MaximumBuffers = 32,
                LogFileMode = EVENT_TRACE_REAL_TIME_MODE,
                FlushTimer = 1,
                LoggerNameOffset = (uint)Marshal.SizeOf<EVENT_TRACE_PROPERTIES>()
            };
            Marshal.StructureToPtr(props, propsPtr, false);
        }

        private static void ZeroMemory(IntPtr ptr, int size)
        {
            for (int i = 0; i < size; i += 8)
            {
                if (i + 8 <= size) Marshal.WriteInt64(ptr, i, 0);
                else
                {
                    for (int j = i; j < size; j++) Marshal.WriteByte(ptr, j, 0);
                    break;
                }
            }
        }

        public void Dispose()
        {
            Stop();
        }

        #region Win32 ETW Interop

        [UnmanagedFunctionPointer(CallingConvention.Winapi)]
        private delegate void EventRecordCallbackDelegate(IntPtr eventRecord);

        [DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
        private static extern uint StartTraceW(out ulong sessionHandle, string sessionName, IntPtr properties);

        [DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
        private static extern uint ControlTraceW(ulong sessionHandle, string sessionName, IntPtr properties, uint controlCode);

        [DllImport("advapi32.dll")]
        private static extern uint EnableTraceEx2(
            ulong traceHandle,
            ref Guid providerId,
            uint controlCode,
            byte level,
            ulong matchAnyKeyword,
            ulong matchAllKeyword,
            uint timeout,
            IntPtr enableParameters);

        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern ulong OpenTraceW(ref EVENT_TRACE_LOGFILEW logfile);

        [DllImport("advapi32.dll")]
        private static extern uint ProcessTrace(ulong[] handleArray, uint handleCount, IntPtr startTime, IntPtr endTime);

        [DllImport("advapi32.dll")]
        private static extern uint CloseTrace(ulong traceHandle);

        [StructLayout(LayoutKind.Sequential)]
        private struct WNODE_HEADER
        {
            public uint BufferSize;
            public uint ProviderId;
            public ulong HistoricalContext;
            public long TimeStamp;
            public Guid Guid;
            public uint ClientContext;
            public uint Flags;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct EVENT_TRACE_PROPERTIES
        {
            public WNODE_HEADER Wnode;
            public uint BufferSize;
            public uint MinimumBuffers;
            public uint MaximumBuffers;
            public uint MaximumFileSize;
            public uint LogFileMode;
            public uint FlushTimer;
            public uint EnableFlags;
            public int AgeLimit;
            public uint NumberOfBuffers;
            public uint FreeBuffers;
            public uint EventsLost;
            public uint BuffersWritten;
            public uint LogBuffersLost;
            public uint RealTimeBuffersLost;
            public IntPtr LoggerThreadId;
            public uint LogFileNameOffset;
            public uint LoggerNameOffset;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct TIME_ZONE_INFORMATION
        {
            public int Bias;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string StandardName;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public short[] StandardDate;
            public int StandardBias;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string DaylightName;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public short[] DaylightDate;
            public int DaylightBias;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct EVENT_TRACE_HEADER
        {
            public ushort Size;
            public ushort FieldTypeFlags;
            public uint Version;
            public uint ThreadId;
            public uint ProcessId;
            public long TimeStamp;
            public Guid Guid;
            public uint KernelTime;
            public uint UserTime;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct EVENT_TRACE
        {
            public EVENT_TRACE_HEADER Header;
            public uint InstanceId;
            public uint ParentInstanceId;
            public Guid ParentGuid;
            public IntPtr MofData;
            public uint MofLength;
            public uint ClientContext;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct TRACE_LOGFILE_HEADER
        {
            public uint BufferSize;
            public uint Version;
            public uint ProviderVersion;
            public uint NumberOfProcessors;
            public long EndTime;
            public uint TimerResolution;
            public uint MaximumFileSize;
            public uint LogFileMode;
            public uint BuffersWritten;
            public Guid LogInstanceGuid;
            public IntPtr LoggerName;
            public IntPtr LogFileName;
            public TIME_ZONE_INFORMATION TimeZone;
            public long BootTime;
            public long PerfFreq;
            public long StartTime;
            public uint ReservedFlags;
            public uint BuffersLost;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct EVENT_TRACE_LOGFILEW
        {
            [MarshalAs(UnmanagedType.LPWStr)]
            public string? LogFileName;
            [MarshalAs(UnmanagedType.LPWStr)]
            public string? LoggerName;
            public long CurrentTime;
            public uint BuffersRead;
            public uint ProcessTraceMode;
            public EVENT_TRACE CurrentEvent;
            public TRACE_LOGFILE_HEADER LogfileHeader;
            public IntPtr BufferCallback;
            public uint BufferSize;
            public uint Filled;
            public uint EventsLost;
            public IntPtr EventRecordCallback;
            public uint IsKernelTrace;
            public IntPtr Context;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct EVENT_DESCRIPTOR
        {
            public ushort Id;
            public byte Version;
            public byte Channel;
            public byte Level;
            public byte Opcode;
            public ushort Task;
            public ulong Keyword;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct EVENT_HEADER
        {
            public ushort Size;
            public ushort HeaderType;
            public ushort Flags;
            public ushort EventProperty;
            public uint ThreadId;
            public uint ProcessId;
            public long TimeStamp;
            public Guid ProviderId;
            public EVENT_DESCRIPTOR EventDescriptor;
            public uint KernelTime;
            public uint UserTime;
            public Guid ActivityId;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct ETW_BUFFER_CONTEXT
        {
            public byte ProcessorNumber;
            public byte Alignment;
            public ushort LoggerId;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct EVENT_RECORD
        {
            public EVENT_HEADER EventHeader;
            public ETW_BUFFER_CONTEXT BufferContext;
            public ushort ExtendedDataCount;
            public ushort UserDataLength;
            public IntPtr ExtendedData;
            public IntPtr UserData;
            public IntPtr UserContext;
        }

        #endregion
    }
}
