# Exercise. One read left

Use `dotnet run -c Release -- exercise` in this folder. The [two implementations](Routes.cs) use the same evidence, decision script and guard. Change just the limit for the unclear note. The final control changes the note while holding the limit at one.

```csharp
await Compare("one read", Vague, 1, false, new("Limit", 2, "NI", 1, 3));
await Compare("two reads", Vague, 2, false, new("Ask", 3, "NI", 2, 3));
await Compare("one clear", Clear, 1, false, new("Digital", 2, "N", 1, 2));
```

The expected values are the answer, number of decisions, ordered tool entries, successful reads and agent client calls. Direct C# must match all but the last count, which is zero for that route.

| Client entry | One read | Two reads |
| --- | --- | --- |
| 1 | Ask for the note. Read it. | Ask for the note. Read it. |
| 2 | Ask for inventory. The guard refuses. | Ask for inventory. Read it. |
| 3 | Return the fixed stop message. | Decide to ask the organizer. |

Read `NI` in the [recorded exercise](runs/exercise.txt) as **two tool entries**. `N` requests the note and `I` requests inventory. With one read left at the start, the inventory attempt still appears in the trace even though the guard prevents the read.

The direct loop stops at the refusal. In the framework run, the result still goes back to the client. That last entry makes no decision in the one-read case. Lowering the read budget saves a record access and leaves the client count unchanged. The saving is one decision and one read. The clearer note eliminates the inventory attempt altogether, taking the agent from three client entries to two. That is the change that saves a chat call.

To explain the count in [Routes.cs](Routes.cs), find `Calls++` before `Respond` and follow the `Limit` branch that returns before `Decisions++`. On the tool side, `Trail` records the attempt before the read guard checks the limit. Run the exercise again to reset every count. Compare [the captures and full output](Comparison.md) with the predicted sequence.

[Chapter 6 project](README.md) · [Recorded comparisons](Comparison.md) · [All projects](../../README.md)
