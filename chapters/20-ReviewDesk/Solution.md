# Block a retry before rollback

In `Program.cs`, insert this block immediately after the line that prints `M7 pending. Reply lost after commit.` Use the original host while it still accepts writes.

```csharp
var retry = host.Submit(corrected, approval);
Require(retry == Result.Paused);
Require(queue.Current == approval);
Require(calendar.Writes == 1 && calendar.Receipt("M7") == expected);
Console.WriteLine("Retry paused. M7 still pending with one write.");
```

Run `dotnet run -c Release` from this chapter’s directory. The original host pauses the retry because M7 is pending. The replacement host can still confirm the original receipt. Testing only after rollback would miss this distinction because the replacement host has writes disabled.
