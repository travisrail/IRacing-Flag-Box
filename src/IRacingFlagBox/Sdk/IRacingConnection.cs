using System.IO.MemoryMappedFiles;
using System.Runtime.InteropServices;

namespace IRacingFlagBox.Sdk;

/// <summary>
/// Manages the connection to iRacing via shared memory (memory-mapped file)
/// and the data-ready event.
/// </summary>
public sealed class IRacingConnection : IDisposable
{
    private const string SharedMemoryName = "Local\\IRSDKMemMapFileName";
    private const string DataValidEventName = "Local\\IRSDKDataValidEvent";
    private const int SharedMemorySize = 1164 * 1024; // ~1.1 MB

    private MemoryMappedFile? _memoryMappedFile;
    private MemoryMappedViewAccessor? _viewAccessor;
    private EventWaitHandle? _dataValidEvent;

    public bool IsConnected { get; private set; }

    /// <summary>
    /// Attempts to open the iRacing shared memory and data-ready event.
    /// Returns true if the connection was established.
    /// </summary>
    public bool TryConnect()
    {
        if (IsConnected)
            return true;

        try
        {
            _memoryMappedFile = MemoryMappedFile.OpenExisting(SharedMemoryName);
            _viewAccessor = _memoryMappedFile.CreateViewAccessor(0, SharedMemorySize, MemoryMappedFileAccess.Read);
            _dataValidEvent = EventWaitHandle.OpenExisting(DataValidEventName);
            IsConnected = true;
            return true;
        }
        catch (FileNotFoundException)
        {
            // iRacing is not running.
            return false;
        }
    }

    /// <summary>
    /// Waits for iRacing to signal that new telemetry data is available.
    /// </summary>
    /// <param name="timeout">Max time to wait.</param>
    /// <returns>True if data is ready; false on timeout.</returns>
    public bool WaitForData(TimeSpan timeout)
    {
        if (_dataValidEvent is null)
            return false;

        return _dataValidEvent.WaitOne(timeout);
    }

    /// <summary>
    /// Reads the SDK header from shared memory.
    /// </summary>
    public IRacingSdkHeader ReadHeader()
    {
        EnsureConnected();
        _viewAccessor!.Read(0, out IRacingSdkHeader header);
        return header;
    }

    /// <summary>
    /// Reads a variable header at the given index.
    /// </summary>
    public VarHeader ReadVarHeader(IRacingSdkHeader header, int index)
    {
        EnsureConnected();
        int offset = header.VarHeaderOffset + index * Marshal.SizeOf<VarHeader>();
        _viewAccessor!.Read(offset, out VarHeader varHeader);
        return varHeader;
    }

    /// <summary>
    /// Reads an integer telemetry variable from the latest data buffer.
    /// </summary>
    public int ReadInt(IRacingSdkHeader header, int varOffset)
    {
        EnsureConnected();
        int bufferOffset = GetLatestBufferOffset(header);
        _viewAccessor!.Read(bufferOffset + varOffset, out int value);
        return value;
    }

    /// <summary>
    /// Reads a float telemetry variable from the latest data buffer.
    /// </summary>
    public float ReadFloat(IRacingSdkHeader header, int varOffset)
    {
        EnsureConnected();
        int bufferOffset = GetLatestBufferOffset(header);
        _viewAccessor!.Read(bufferOffset + varOffset, out float value);
        return value;
    }

    /// <summary>
    /// Reads a double telemetry variable from the latest data buffer.
    /// </summary>
    public double ReadDouble(IRacingSdkHeader header, int varOffset)
    {
        EnsureConnected();
        int bufferOffset = GetLatestBufferOffset(header);
        _viewAccessor!.Read(bufferOffset + varOffset, out double value);
        return value;
    }

    /// <summary>
    /// Reads a boolean telemetry variable from the latest data buffer.
    /// </summary>
    public bool ReadBool(IRacingSdkHeader header, int varOffset)
    {
        EnsureConnected();
        int bufferOffset = GetLatestBufferOffset(header);
        _viewAccessor!.Read(bufferOffset + varOffset, out byte value);
        return value != 0;
    }

    /// <summary>
    /// Reads the session info YAML string from shared memory.
    /// </summary>
    public string ReadSessionInfo(IRacingSdkHeader header)
    {
        EnsureConnected();
        byte[] bytes = new byte[header.SessionInfoLen];
        _viewAccessor!.ReadArray(header.SessionInfoOffset, bytes, 0, bytes.Length);
        int nullIndex = Array.IndexOf(bytes, (byte)0);
        int length = nullIndex >= 0 ? nullIndex : bytes.Length;
        return System.Text.Encoding.Latin1.GetString(bytes, 0, length);
    }

    /// <summary>
    /// Finds a variable header by name and returns it, or null if not found.
    /// </summary>
    public VarHeader? FindVariable(IRacingSdkHeader header, string name)
    {
        for (int i = 0; i < header.NumVars; i++)
        {
            var varHeader = ReadVarHeader(header, i);
            if (varHeader.Name == name)
                return varHeader;
        }
        return null;
    }

    private int GetLatestBufferOffset(IRacingSdkHeader header)
    {
        int latest = 0;
        for (int i = 1; i < header.NumBuf; i++)
        {
            if (header.VarBuf[i].TickCount > header.VarBuf[latest].TickCount)
                latest = i;
        }
        return header.VarBuf[latest].BufOffset;
    }

    private void EnsureConnected()
    {
        if (!IsConnected || _viewAccessor is null)
            throw new InvalidOperationException("Not connected to iRacing. Call TryConnect() first.");
    }

    public void Dispose()
    {
        _dataValidEvent?.Dispose();
        _viewAccessor?.Dispose();
        _memoryMappedFile?.Dispose();
        _dataValidEvent = null;
        _viewAccessor = null;
        _memoryMappedFile = null;
        IsConnected = false;
    }
}
