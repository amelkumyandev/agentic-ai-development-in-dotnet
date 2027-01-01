using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;

internal sealed record Original([property: JsonRequired] string Room);
internal sealed record Lookup([property: JsonRequired] string Room, int? Floor = null);
internal sealed record Proposal([property: JsonRequired] string Room, string? Organizer = null);
internal sealed record Observation(string Room, int Seats);
internal sealed record Reply(string Code, Observation? Value = null);

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    GenerationMode = JsonSourceGenerationMode.Metadata)]
[JsonSerializable(typeof(Original))]
[JsonSerializable(typeof(Lookup))]
[JsonSerializable(typeof(Proposal))]
[JsonSerializable(typeof(Reply))]
internal partial class Wire : JsonSerializerContext;

[JsonSerializable(typeof(Reply))]
internal partial class Incomplete : JsonSerializerContext;

internal static class Contracts
{
    public static void Metadata()
    {
        const string json = """{"room":"Cedar","floor":2}""";
        try
        {
            JsonSerializer.Deserialize(json, typeof(Lookup), Incomplete.Default);
            throw new InvalidDataException("Missing type unexpectedly resolved");
        }
        catch (InvalidOperationException) when (Incomplete.Default.GetTypeInfo(typeof(Lookup)) is null)
        {
            Console.WriteLine("Reply only | Lookup missing | cannot bind");
        }
        var input = JsonSerializer.Deserialize(json, Wire.Default.Lookup)!;
        Host.Check(input == new Lookup("Cedar", 2));
        Console.WriteLine($"With Lookup | {input.Room} | floor {input.Floor}");
    }

    public static void Publish(Action replay)
    {
        string file = OperatingSystem.IsWindows() ? "RoomTools.exe" : "RoomTools";
        string exe = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,
            "..", "..", "trimmed", file));
        if (!File.Exists(exe))
            throw new FileNotFoundException("Run Verify.ps1 -Chapter 5 from the repository root.", exe);

        var start = new ProcessStartInfo(exe) { UseShellExecute = false,
            RedirectStandardOutput = true, ArgumentList = { "probe" } };
        using var child = Process.Start(start)!;
        var output = child.StandardOutput.ReadToEndAsync();
        using var expected = new StringWriter();
        var screen = Console.Out;
        try { Console.SetOut(expected); replay(); }
        finally { Console.SetOut(screen); }
        if (!child.WaitForExit(30000)) { child.Kill(true); throw new TimeoutException(); }
        Host.Check(child.ExitCode == 0 && output.Result == expected.ToString());
        Metadata();
        Console.WriteLine($"Regular reflection default | {JsonSerializer.IsReflectionEnabledByDefault}");
        Console.WriteLine("Trimmed reflection default | False (asserted in child)");
        Console.WriteLine("11 cases + metadata match | all cuts, late tails and limits included");
    }
}
