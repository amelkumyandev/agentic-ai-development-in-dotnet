# Worked change

Keep the slow reader connected in one run. In the other, disconnect it. The caller and host share a test process so the caller can trigger a deadline deterministically after observing the competing response. Repeat for both slot limits.

Add these lines immediately before `app.MapGet`.

```csharp
bool testDeadline = args.Contains("--deadline", StringComparer.Ordinal);
using var toolDeadline = new CancellationTokenSource();
```

Replace the line declaring `work`. The slow operation has its own deadline. Later requests must stay usable.

```csharp
using var work = CancellationTokenSource.CreateLinkedTokenSource(
    aborted, stop.Token, mode == "slow" ? toolDeadline.Token : CancellationToken.None);
```

Replace the original cancellation catch with these handlers. The existing `released` check now requires the expected reason and exactly one event.

```csharp
catch (OperationCanceledException) when (aborted.IsCancellationRequested)
{
    Console.WriteLine("Reader disconnected.");
    cancelled = !testDeadline;
}
catch (OperationCanceledException) when (mode == "slow" && toolDeadline.IsCancellationRequested)
{
    Console.WriteLine("Tool deadline elapsed.");
    cancelled = testDeadline;
}
```

Replace the caller's line that prints “Closing the slow reader” with the following inside the response scope.

```csharp
Console.WriteLine("Competing request checked.");
if (testDeadline)
{
    toolDeadline.CancelAfter(TimeSpan.Zero);
    if (!await released.Task.WaitAsync(stop.Token))
        throw new InvalidOperationException("Expected the tool deadline.");
}
```

Run both cases from the project folder.

```shell
dotnet run -c Release
dotnet run -c Release -- --deadline
```

Expect “Reader disconnected” twice in the first run and “Tool deadline elapsed” twice in the second. The next read completes in both configurations. The test triggers the timer after the competing request to avoid relying on machine speed. If both signals are already set when the filters run, the first matching filter wins. This ordering cannot tell you which signal arrived first.
