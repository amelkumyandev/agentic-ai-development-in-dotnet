using System.Diagnostics;
using static Recovery;

static class Crash
{
    const int Stopped = 37;

    public static void Worker(string[] args)
    {
        var dir = new DirectoryInfo(Environment.CurrentDirectory);
        string root = Path.TrimEndingDirectorySeparator(Path.GetTempPath());
        if (args is not ["worker", var key, var cut]
            || dir.Parent?.FullName != root || dir.LinkTarget != null
            || !dir.Name.StartsWith("ResumeReview-", StringComparison.Ordinal)
            || !Guid.TryParseExact(key, "N", out _)
            || File.ReadAllText("trial.key") != key)
            throw new InvalidOperationException("Run the starter instead.");

        var data = new Journal(dir.FullName);
        data.Save(Intent);
        if (cut == "before") Environment.Exit(Stopped);
        data.Append(M7);
        if (cut == "after") Environment.Exit(Stopped);
        data.Save(Intent with { Stage = Phase.Complete });
    }

    public static void Run(Trial trial, string cut)
    {
        string key = Guid.NewGuid().ToString("N");
        File.WriteAllText(Path.Combine(trial.Folder, "trial.key"), key);
        var start = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = trial.Folder, UseShellExecute = false,
            ArgumentList = { typeof(Crash).Assembly.Location,
                             "worker", key, cut }
        };
        using var child = Process.Start(start)
            ?? throw new InvalidOperationException("Child did not start");
        int expected = cut == "none" ? 0 : Stopped;
        if (!child.WaitForExit(20_000) || child.ExitCode != expected)
            throw new InvalidOperationException("Unexpected worker exit");

        var stage = cut == "none" ? Phase.Complete : Phase.Pending;
        if (trial.Data.Load() != (Intent with { Stage = stage }) ||
            !trial.Data.Rows().SequenceEqual(cut == "before" ? [] : new[] { M7 }))
            throw new InvalidOperationException("Wrong recovery image");
    }
}
