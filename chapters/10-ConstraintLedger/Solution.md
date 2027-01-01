# Worked exercise. The organizer moves the deadline

First run `dotnet run -c Release -- exercise`. Apply the same two changes to each selector. The host has assigned U4 sequence 8 and T5 sequence 9. Only an organizer can set the search limit. The directory can describe opening hours.

| Additional turns | Last time from anyone | Latest organizer deadline |
| --- | --- | --- |
| None | U1 admits 14:30 | U1 admits 14:30 |
| T5 | T5 admits both starts | U1 admits 14:30 |
| U4 | U4 admits neither | U4 admits neither |
| U4, then T5 | T5 admits both starts | U4 admits neither |

The lower right cell is the important one. The result is empty because the organizer set 14:00 as an exclusive limit. An empty candidate set after an authorized search and an unconfirmed instruction both show zero starts. They should leave different traces.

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

Reset by running either command again. [Compare the captures and text](Comparison.md).
