using System.Diagnostics;
using System.Text.Json;

var now = new DateTimeOffset(2026, 6, 4, 9, 0, 0, TimeSpan.Zero);
if (args is ["--resume", var folder])
{
    // A new process receives a directory, never the previous session object.
    var reopened = new Preferences(folder);
    Check("After restart", reopened.Load("Alex", now), "Digital");
    Check("Other account", reopened.Load("Sam", now), "Whiteboard");
    Check("At expiry", reopened.Load("Alex", now.AddDays(1)), null);
    return;
}

var work = Directory.CreateTempSubdirectory("PreferenceStore-");
try
{
    var store = new Preferences(work.FullName);
    store.Save("Alex", "Digital", now.AddDays(1), consent: true);
    store.Save("Sam", "Whiteboard", now.AddDays(2), consent: true);
    store.Save("Alex", "Chalk", now.AddDays(3), consent: false);
    Check("No consent to replace", store.Load("Alex", now), "Digital");
    string? thisMeeting = "Whiteboard";
    Check("One meeting only", thisMeeting ?? store.Load("Alex", now), "Whiteboard");

    var start = new ProcessStartInfo("dotnet") { UseShellExecute = false };
    start.ArgumentList.Add(typeof(Preferences).Assembly.Location);
    start.ArgumentList.Add("--resume");
    start.ArgumentList.Add(work.FullName);
    using var child = Process.Start(start) ?? throw new InvalidOperationException("Restart failed.");
    await child.WaitForExitAsync();
    if (child.ExitCode != 0)
        throw new InvalidOperationException("The restarted reader failed.");

    Comparison.Run(store, work.FullName, now);
    store.Delete("Alex");
    Check("After deletion", store.Load("Alex", now), null);
    Check("Sam unaffected", store.Load("Sam", now), "Whiteboard");
}
finally
{
    work.Delete(recursive: true);
}

static void Check(string label, string? actual, string? expected)
{
    if (actual != expected)
        throw new InvalidOperationException($"Unexpected preference for {label}.");
    Console.WriteLine($"{label} -> {actual ?? "none"}");
}

sealed class Preferences(string folder)
{
    private string FileFor(string account) => Path.Combine(folder, account switch
    {
        "Alex" => "alex.json",
        "Sam" => "sam.json",
        _ => throw new ArgumentException("Unknown account.")
    });

    public void Save(string account, string board, DateTimeOffset expires, bool consent)
    {
        if (consent)
            File.WriteAllText(FileFor(account), JsonSerializer.Serialize(new Preference(account, board, expires)));
    }

    public string? Load(string account, DateTimeOffset now)
    {
        var path = FileFor(account);
        if (!File.Exists(path))
            return null;
        var fact = JsonSerializer.Deserialize<Preference>(File.ReadAllText(path));
        return fact?.Owner == account && now < fact.Expires ? fact.Board : null;
    }

    public void Delete(string account) => File.Delete(FileFor(account));
}

record Preference(string Owner, string Board, DateTimeOffset Expires);
