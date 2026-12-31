# Chapter 3. From a chat response to a C# value

[Open RequestReader source](Program.cs)    [Project file](RequestReader.csproj)

Use [IChatClient](https://learn.microsoft.com/en-us/dotnet/ai/ichatclient) with hand-authored JSON replies. The local client checks the request shape and returns a fixture. This exercise tests validation of complete replies without a live model.

## Run

From this directory, run

```shell
dotnet run -c Release
```

Only the valid digital-board interval reaches the synthetic search. An absent end field reports `Missing end`. An explicit null produces `Clarify end`.

## Failure check and reset

An end before the start produces `End must follow start`. Restoring 14:00 yields a valid interval. Malformed JSON and unknown equipment stop before search. A failed assertion exits with a nonzero status.

Run the same command again. Every run rebuilds the in-memory examples.

## Exercise

A dated request needs a time zone. Extend the parser to accept 2026-12-30 in UTC, the one dated slot in this office fixture. Keep asking for the zone when it is missing and reject dates outside the fixture.

[Check your solution](Solution.md)

[All chapter projects](../../README.md)    [Next chapter. Build a bounded agent loop](../04-BoardFinder/)
