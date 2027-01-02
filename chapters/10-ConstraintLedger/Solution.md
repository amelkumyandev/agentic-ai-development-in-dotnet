# Worked exercise. The organizer moves the deadline

Work from this project directory. Before `dotnet run -c Release -- exercise`, mark who supplied each time. The host gave U4 sequence 8 and T5 sequence 9. U4 changes the organizer’s deadline. T5 reports opening hours. Both statements can be true.

| Additional turns | Last time from anyone | Latest organizer deadline |
| --- | --- | --- |
| None | U1 admits 14:30 | U1 admits 14:30 |
| T5 | T5 admits both starts | U1 admits 14:30 |
| U4 | U4 admits neither | U4 admits neither |
| U4, then T5 | T5 admits both starts | U4 admits neither |

On the T5 and U4-plus-T5 rows, the last-time selector offers both starts. The organizer’s rule gives different answers. T5 alone leaves 14:30 available under U1. Under U4 even 14:30 is too late. The original row is a control against always returning an empty list. If every update were an organizer deadline delivered in order, taking the last would suffice.

[Recover](Comparison.cs) filters on speaker and field before selecting the greatest host sequence. Its input must be a complete snapshot for one task with immutable source revisions. The return value retains the time and its source.

```csharp
    internal static Deadline? Recover(IEnumerable<Turn> turns)
    {
        var row = turns.Where(t => t.Who == Speaker.Organizer &&
            t.Before.HasValue).MaxBy(t => t.Seq);
        return row?.Before is TimeOnly time ? new(time, row.Id) : null;
    }
```

See [Latest, Deliver and Rebuild](Ledger.cs) for the executable checks. Run `dotnet run -c Release -- revision` to deliver U1 after U4. Arrival order would revive the old instruction. Run `dotnet run -c Release -- request` to see one call with no hits under U4, and zero calls when U1 is gone and U4 never arrived. Removing a source does not mean that the user removed a limit. This exercise has no instruction for withdrawing a deadline.

Read the last two rows of `request` as replies to the organizer. Under U4, “Neither listed start is before two” follows from one search. With U1 missing and no U4, ask for the deadline. No search took place. Confirm both call counts in [Claude Code](runs/request-claude.txt) and [ChatGPT Codex](runs/request-codex.txt). Each invocation starts with fresh history. [Compare the captures and text](Comparison.md).

[Chapter 10 project](README.md) · [Recorded comparisons](Comparison.md) · [All projects](../../README.md)
