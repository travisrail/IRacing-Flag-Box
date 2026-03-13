# IRacing Flag Box

## Overview
An external iRacing application that reads live telemetry data (flags, lap info, speed, etc.) from iRacing's shared memory SDK. Designed to drive a physical or virtual flag box display.

## Tech Stack
- **.NET 8** (Windows-only, `net8.0-windows`) — required for `MemoryMappedFile` and Win32 named events
- **C# 12** with nullable reference types and implicit usings enabled

## Project Structure
```
IRacingFlagBox.sln                      # Solution file
src/IRacingFlagBox/
  IRacingFlagBox.csproj                 # Project targeting net8.0-windows
  Program.cs                           # Entry point — connect loop & flag change handler
  Sdk/
    IRacingSdkHeader.cs                 # Struct definitions matching iRacing shared memory layout
    IRacingConnection.cs                # Low-level shared memory + event handle access
    TelemetryReader.cs                  # High-level telemetry variable reader with caching
    Flags.cs                           # SessionFlag enum (bitfield) and FlagState model
```

## Build & Run
```bash
dotnet build
dotnet run --project src/IRacingFlagBox
```
Must be run on Windows with iRacing running (it reads `Local\IRSDKMemMapFileName` shared memory).

## How the iRacing SDK Connection Works
1. **Shared memory**: iRacing exposes telemetry via a memory-mapped file (`Local\IRSDKMemMapFileName`)
2. **Data-ready event**: A named event (`Local\IRSDKDataValidEvent`) signals when new data is available
3. **Header**: The first bytes contain `IRacingSdkHeader` with offsets to variable headers and data buffers
4. **Variables**: Each telemetry variable (e.g., `SessionFlags`, `Speed`, `Lap`) has a `VarHeader` describing its type and offset
5. **Data buffers**: Up to 4 rotating buffers; always read from the one with the highest `TickCount`

## Key Conventions
- All SDK interop structs use `[StructLayout(LayoutKind.Sequential)]` to match C memory layout
- `TelemetryReader` caches `VarHeader` lookups; call `ClearCache()` on session change
- Flag changes are detected by comparing `SessionFlag` bitfield values between ticks
- The `OnFlagChanged` method in `Program.cs` is the integration point for hardware output

## Adding New Telemetry Variables
1. Add a method to `TelemetryReader.cs` that calls the appropriate `Read*Var` helper with the iRacing variable name
2. iRacing variable names are documented at: https://github.com/iRacingSDK

## Common iRacing Telemetry Variables
| Variable | Type | Description |
|----------|------|-------------|
| `SessionFlags` | bitfield | Active flags (see `SessionFlag` enum) |
| `Lap` | int | Current lap number |
| `Speed` | float | Car speed in m/s |
| `FuelLevel` | float | Fuel remaining in liters |
| `OnPitRoad` | bool | Whether car is on pit road |
| `SessionTime` | double | Session elapsed time in seconds |
