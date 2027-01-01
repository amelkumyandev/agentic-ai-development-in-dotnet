# Chapter 4. Build a bounded agent loop

[Open BoardFinder source](Program.cs)    [Project file](BoardFinder.csproj)

Follow a scripted agent deciding which record to read for meeting series S7. The host allows three decisions and two reads. The note can establish which board was used. The room inventory can establish only what was available.

[Compare the two approaches in code](Comparison.md)    Count the effects of skipping a guard.

## Run

From this directory, run

```shell
dotnet run -c Release
```

Compare the fixed two-read workflow with conditional C# and a scripted loop. Both conditional routes use one read for the explicit digital-board note. The unclear note takes two reads and ends with `Ask`. The corridor note supports `Whiteboard`.

## Failure check and reset

The extra request stops at two reads. Guessing from an unclear note yields `Unsupported`. A foreign series reaches no record. Replace the extra request with a question to get the normal unclear-note result. A failed assertion exits with a nonzero status.

Run the same command again. Every run rebuilds the in-memory examples.

## Exercise

The last two cases start with the misspelled source `notes`. Predict which case still permits an answer within three turns. Trace where the invalid request spends a turn without spending a read. Then disable the single correction and observe which assertion fails first.

[Check your solution](Solution.md)

[All chapter projects](../../README.md)    [Next chapter. Tools as C# contracts](../05-RoomTools/)
