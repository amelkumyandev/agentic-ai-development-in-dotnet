# Chapter 6. The same task in Microsoft Agent Framework

[Open FrameworkRoute source](Program.cs)    [Project file](FrameworkRoute.csproj)

Compare direct C# with a [Microsoft Agent Framework function tool](https://learn.microsoft.com/en-us/agent-framework/agents/tools/function-tools). Both routes use the same synthetic notes, scripted decisions and per-run read policy. The framework creates a real session and invokes a local tool through a scripted chat client.

[Compare the two approaches in code](Comparison.md)    Find the state that survives a fresh session.

## Run

From this directory, run

```shell
dotnet run -c Release
```

An explicit note yields `Digital` after one read. The unclear note yields `Ask` after two. `Turns` counts script decisions. `Attempts` counts entries to the tool. `Reads` counts permitted record reads. The final field counts entries to the scripted chat client. The last pair reuses a spent tool scope and then starts with a fresh scope.

## Failure check and reset

A third tool request receives `Limit`. The host still records two reads. The framework calls the client a fourth time, where a local guard returns the stop response without another scripted decision. The normal unclear-note case ends by asking a question instead. A failed assertion exits with a nonzero status.

Run the same command again. Every run rebuilds the in-memory examples.

## Exercise

Lower the limit from two reads to one for the unclear case. Predict the tool attempts, actual reads, decisions and client calls. Check the prediction against the two lines labeled `one read`.

[Check your solution](Solution.md)

[All chapter projects](../../README.md)    [Next chapter. Connect a tool through the Model Context Protocol](../07-DirectoryBridge/)
