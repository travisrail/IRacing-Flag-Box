namespace IRacingFlagBox.Sdk;

/// <summary>
/// iRacing session flags. These are bitfield values read from the "SessionFlags" telemetry variable.
/// Multiple flags can be active simultaneously.
/// </summary>
[Flags]
public enum SessionFlag : uint
{
    None = 0x0000_0000,

    // Global flags
    Checkered    = 0x0000_0001,
    White        = 0x0000_0002,
    Green        = 0x0000_0004,
    Yellow       = 0x0000_0008,
    Red          = 0x0000_0010,
    Blue         = 0x0000_0020,
    Debris       = 0x0000_0040,
    Crossed      = 0x0000_0080,
    YellowWaving = 0x0000_0100,
    OneLapToGreen = 0x0000_0200,
    GreenHeld    = 0x0000_0400,
    TenToGo      = 0x0000_0800,
    FiveToGo     = 0x0000_1000,
    RandomWaving = 0x0000_2000,
    Caution      = 0x0000_4000,
    CautionWaving = 0x0000_8000,

    // Driver flags
    Black       = 0x0001_0000,
    Disqualify  = 0x0002_0000,
    Servicible  = 0x0004_0000, // Car can be serviced (pit)
    Furled      = 0x0008_0000,
    Repair      = 0x0010_0000,

    // Start lights
    StartHidden = 0x1000_0000,
    StartReady  = 0x2000_0000,
    StartSet    = 0x4000_0000,
    StartGo     = 0x8000_0000,
}

/// <summary>
/// Parsed flag state from a single telemetry tick.
/// </summary>
public sealed class FlagState
{
    public SessionFlag RawFlags { get; init; }
    public DateTimeOffset Timestamp { get; init; }

    // Convenience properties
    public bool IsGreen => RawFlags.HasFlag(SessionFlag.Green);
    public bool IsYellow => RawFlags.HasFlag(SessionFlag.Yellow) || RawFlags.HasFlag(SessionFlag.Caution);
    public bool IsRed => RawFlags.HasFlag(SessionFlag.Red);
    public bool IsBlue => RawFlags.HasFlag(SessionFlag.Blue);
    public bool IsWhite => RawFlags.HasFlag(SessionFlag.White);
    public bool IsCheckered => RawFlags.HasFlag(SessionFlag.Checkered);
    public bool IsBlack => RawFlags.HasFlag(SessionFlag.Black);
    public bool IsDebris => RawFlags.HasFlag(SessionFlag.Debris);
    public bool IsMeatball => RawFlags.HasFlag(SessionFlag.Repair);

    public override string ToString()
    {
        if (RawFlags == SessionFlag.None)
            return "No flags";

        var active = new List<string>();
        if (IsCheckered) active.Add("CHECKERED");
        if (IsGreen) active.Add("GREEN");
        if (IsYellow) active.Add("YELLOW");
        if (IsRed) active.Add("RED");
        if (IsBlue) active.Add("BLUE");
        if (IsWhite) active.Add("WHITE");
        if (IsBlack) active.Add("BLACK");
        if (IsDebris) active.Add("DEBRIS");
        if (IsMeatball) active.Add("MEATBALL");
        return string.Join(" | ", active);
    }
}
