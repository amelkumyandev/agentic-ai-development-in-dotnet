# Chapter 5. Tools as C# contracts

[Open RoomTools source](Program.cs)    [Project file](RoomTools.csproj)

Dispatch one read-only tool named `inventory`. The host supplies the organizer identity. The JSON argument object can supply only `room`. The store exposes room name and capacity.

[Compare the two approaches in code](Comparison.md)    Follow duplicate and unexpected fields into the store.

## Run

From this directory, run

```shell
dotnet run -c Release
```

Cedar returns eight seats and one read. Each output line reports the number of store reads for that request.

## Failure check and reset

The program rejects [duplicate JSON properties](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.jsonserializeroptions.allowduplicateproperties), an organizer field, an inaccessible room and an unknown tool before the store runs. Retrying with only the allowed Cedar argument succeeds. A failed assertion exits with a nonzero status.

Run the same command again. Every run rebuilds the in-memory examples.

## Exercise

Add an optional integer floor. Cedar belongs to floor 2. Prove that a wrong floor or a forged organizer still results in zero store reads.

[Check your solution](Solution.md)

[All chapter projects](../../README.md)    [Next chapter. The same task in Microsoft Agent Framework](../06-FrameworkRoute/)
