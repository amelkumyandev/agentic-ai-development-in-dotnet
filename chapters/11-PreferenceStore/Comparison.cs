using System.Text.Json;

static class Comparison
{
    public static void Run(Preferences store, string folder, DateTimeOffset now)
    {
        string path = Path.Combine(folder, "alex.json");
        byte[] original = File.ReadAllBytes(path);

        // A file can still be present when its fact is no longer valid.
        Compare("Current", now, "Digital", "Digital");
        Compare("At expiry", now.AddDays(1), "Digital", null);
        try
        {
            // Simulate a misfiled record in this disposable test directory.
            File.Copy(Path.Combine(folder, "sam.json"), path, overwrite: true);
            Compare("Wrong owner", now, "Whiteboard", null);
        }
        finally
        {
            File.WriteAllBytes(path, original);
        }
        Compare("Restored", now, "Digital", "Digital");

        void Compare(string label, DateTimeOffset at,
            string expectedBlind, string? expectedChecked)
        {
            byte[] contents = File.ReadAllBytes(path);
            string? blind = JsonSerializer.Deserialize<Preference>(contents)?.Board;
            string? validated = store.Load("Alex", at);
            if (blind != expectedBlind || validated != expectedChecked ||
                !contents.SequenceEqual(File.ReadAllBytes(path)))
                throw new InvalidOperationException($"Wrong read for {label}.");

            Console.WriteLine($"{label} | file only: {blind} | " +
                $"owner and expiry: {validated ?? "none"}");
        }
    }
}
