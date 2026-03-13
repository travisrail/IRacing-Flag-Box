namespace IRacingFlagBox.Sdk;

/// <summary>
/// High-level reader that extracts meaningful telemetry values from the raw SDK connection.
/// Caches variable offsets after first lookup for performance.
/// </summary>
public sealed class TelemetryReader
{
    private readonly IRacingConnection _connection;
    private readonly Dictionary<string, VarHeader> _varCache = new();

    public TelemetryReader(IRacingConnection connection)
    {
        _connection = connection;
    }

    /// <summary>
    /// Reads the current session flags from iRacing telemetry.
    /// </summary>
    public FlagState ReadFlags()
    {
        var header = _connection.ReadHeader();
        var flagValue = ReadIntVar(header, "SessionFlags");

        return new FlagState
        {
            RawFlags = (SessionFlag)(uint)flagValue,
            Timestamp = DateTimeOffset.UtcNow,
        };
    }

    /// <summary>
    /// Reads the current lap number for the player's car.
    /// </summary>
    public int ReadCurrentLap()
    {
        var header = _connection.ReadHeader();
        return ReadIntVar(header, "Lap");
    }

    /// <summary>
    /// Reads the player's current speed in m/s.
    /// </summary>
    public float ReadSpeed()
    {
        var header = _connection.ReadHeader();
        return ReadFloatVar(header, "Speed");
    }

    /// <summary>
    /// Reads whether the player is currently on pit road.
    /// </summary>
    public bool ReadIsOnPitRoad()
    {
        var header = _connection.ReadHeader();
        return ReadBoolVar(header, "OnPitRoad");
    }

    /// <summary>
    /// Reads the current fuel level in liters.
    /// </summary>
    public float ReadFuelLevel()
    {
        var header = _connection.ReadHeader();
        return ReadFloatVar(header, "FuelLevel");
    }

    /// <summary>
    /// Clears the cached variable offsets. Call this if the session changes.
    /// </summary>
    public void ClearCache()
    {
        _varCache.Clear();
    }

    private VarHeader GetVarHeader(IRacingSdkHeader header, string name)
    {
        if (_varCache.TryGetValue(name, out var cached))
            return cached;

        var varHeader = _connection.FindVariable(header, name)
            ?? throw new InvalidOperationException($"Telemetry variable '{name}' not found.");

        _varCache[name] = varHeader;
        return varHeader;
    }

    private int ReadIntVar(IRacingSdkHeader header, string name)
    {
        var varHeader = GetVarHeader(header, name);
        return _connection.ReadInt(header, varHeader.Offset);
    }

    private float ReadFloatVar(IRacingSdkHeader header, string name)
    {
        var varHeader = GetVarHeader(header, name);
        return _connection.ReadFloat(header, varHeader.Offset);
    }

    private bool ReadBoolVar(IRacingSdkHeader header, string name)
    {
        var varHeader = GetVarHeader(header, name);
        return _connection.ReadBool(header, varHeader.Offset);
    }
}
