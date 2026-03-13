using IRacingFlagBox.Sdk;

Console.WriteLine("IRacing Flag Box - Starting...");
Console.WriteLine("Waiting for iRacing to launch...");
Console.WriteLine("Press Ctrl+C to exit.");
Console.WriteLine();

using var connection = new IRacingConnection();
var reader = new TelemetryReader(connection);
SessionFlag previousFlags = SessionFlag.None;

// Handle graceful shutdown.
using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

try
{
    await RunAsync(cts.Token);
}
catch (OperationCanceledException)
{
    // Expected on Ctrl+C.
}

Console.WriteLine("Shutting down.");

async Task RunAsync(CancellationToken cancellationToken)
{
    while (!cancellationToken.IsCancellationRequested)
    {
        // Try to connect if not already connected.
        if (!connection.IsConnected)
        {
            if (!connection.TryConnect())
            {
                await Task.Delay(TimeSpan.FromSeconds(3), cancellationToken);
                continue;
            }

            Console.WriteLine("Connected to iRacing!");
            reader.ClearCache();
            previousFlags = SessionFlag.None;
        }

        // Wait for new telemetry data (up to 100ms timeout).
        if (!connection.WaitForData(TimeSpan.FromMilliseconds(100)))
            continue;

        try
        {
            var flagState = reader.ReadFlags();

            // Only log when flags change.
            if (flagState.RawFlags != previousFlags)
            {
                Console.WriteLine($"[{flagState.Timestamp:HH:mm:ss.fff}] Flags: {flagState}");
                previousFlags = flagState.RawFlags;

                OnFlagChanged(flagState);
            }
        }
        catch (InvalidOperationException)
        {
            // Connection lost, will reconnect on next iteration.
            Console.WriteLine("Connection to iRacing lost. Reconnecting...");
            connection.Dispose();
        }
    }
}

void OnFlagChanged(FlagState flagState)
{
    // TODO: This is where you wire up your flag box hardware/display output.
    // Examples:
    //   - Send serial data to an Arduino-based flag box
    //   - Update a WPF/WinForms/MAUI UI
    //   - Control RGB LEDs via HID
    //   - Send UDP to a networked display

    if (flagState.IsGreen)
        Console.ForegroundColor = ConsoleColor.Green;
    else if (flagState.IsYellow)
        Console.ForegroundColor = ConsoleColor.Yellow;
    else if (flagState.IsRed)
        Console.ForegroundColor = ConsoleColor.Red;
    else if (flagState.IsBlue)
        Console.ForegroundColor = ConsoleColor.Blue;
    else if (flagState.IsWhite)
        Console.ForegroundColor = ConsoleColor.White;
    else if (flagState.IsCheckered)
        Console.ForegroundColor = ConsoleColor.Magenta;
    else
        Console.ResetColor();

    Console.WriteLine($"  >> FLAG: {flagState}");
    Console.ResetColor();
}
