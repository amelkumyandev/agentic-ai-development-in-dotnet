# Chapter 1. When a workflow is enough

[Open RouteChoice source](Program.cs)    [Project file](RouteChoice.csproj)

Use a confirmed form field to select a room. The quoted words keep the original request visible. The program performs no language analysis and has no booking operation.

## Run

From this directory, run

```shell
dotnet run -c Release
```

Six people requesting a digital board get `Birch at 13:00`. Ash starts earlier but has only four seats. A whiteboard request selects Cedar.

## Failure check and reset

Both unresolved requests ask which kind of board the organizer needs. Supplying the confirmed type resolves the question. A group of nine still has no match. A failed assertion exits with a nonzero status.

Run the same command again. Every run rebuilds the in-memory examples.

## Exercise

Add two digital rooms with eight seats at 13:00. Rank ties by shortest walk in metres, then by room ID. Reverse their input order to check the result.

[Check your solution](Solution.md)

[All chapter projects](../../README.md)    [Next chapter. What a language model sees](../02-PromptWindow/)
