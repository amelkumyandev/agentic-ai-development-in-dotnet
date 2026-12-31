# Replay a delayed lookup

In `Program.cs`, add this block immediately after the line that prints `M7 without the lookup span = unknown`.

```csharp
var delayed = snapshot.Single(s => s.Operation == "M7" && s.Name == "lookup");
var view = incomplete.ToList();
if (Classify(view) != "unknown")
    throw new InvalidOperationException("Premature confirmation.");
view.Add(delayed);
if (Classify(view) != "confirmed")
    throw new InvalidOperationException("The late lookup was missed.");
Console.WriteLine($"M7 after delayed lookup = {Classify(view)}");
```

Run `dotnet run -c Release` from this chapter’s directory. The view starts with only M7’s move. It reports `unknown` until the matching lookup arrives, then prints `confirmed`. M8 never enters this view.
