using System.Runtime.InteropServices;

namespace IRacingFlagBox.Sdk;

/// <summary>
/// Maps to the iRacing SDK shared memory header structure.
/// See: https://github.com/iRacingSDK for reference.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct IRacingSdkHeader
{
    /// <summary>SDK version.</summary>
    public int Version;

    /// <summary>Status field (1 = connected).</summary>
    public int Status;

    /// <summary>Ticks per second for the tick rate.</summary>
    public int TickRate;

    /// <summary>Incremented when session info string changes.</summary>
    public int SessionInfoUpdate;

    /// <summary>Length of the session info string.</summary>
    public int SessionInfoLen;

    /// <summary>Offset to the session info string in shared memory.</summary>
    public int SessionInfoOffset;

    /// <summary>Number of telemetry variables.</summary>
    public int NumVars;

    /// <summary>Offset to the variable header array.</summary>
    public int VarHeaderOffset;

    /// <summary>Number of data buffers.</summary>
    public int NumBuf;

    /// <summary>Length of each data buffer line.</summary>
    public int BufLen;

    // Padding to reach the buffer info array (2 ints of padding).
    public int Pad1;
    public int Pad2;

    /// <summary>Telemetry data buffers (max 4).</summary>
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
    public VarBuf[] VarBuf;
}

[StructLayout(LayoutKind.Sequential)]
public struct VarBuf
{
    /// <summary>Used to detect changes in data.</summary>
    public int TickCount;

    /// <summary>Offset into shared memory where this buffer starts.</summary>
    public int BufOffset;

    // Padding.
    public int Pad1;
    public int Pad2;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
public struct VarHeader
{
    /// <summary>Type of the variable (see VarType enum).</summary>
    public int Type;

    /// <summary>Offset into the data buffer.</summary>
    public int Offset;

    /// <summary>Number of entries (for arrays).</summary>
    public int Count;

    public int CountAsTime;

    /// <summary>Variable name.</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
    public string Name;

    /// <summary>Description.</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
    public string Desc;

    /// <summary>Unit (e.g., "kg/m^2").</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
    public string Unit;
}

public enum VarType
{
    Char = 0,
    Bool = 1,
    Int = 2,
    BitField = 3,
    Float = 4,
    Double = 5,
}
