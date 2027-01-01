# Which request did the lookup settle?

Run `dotnet run -c Release` here. In [Program.cs](Program.cs), the listener records two overlapping requests. Each request has a root span for the run and two child spans for the move and the lookup. A span is the record of one observed operation. The children carry the identifier of their parent.

Both lookups eventually say `confirmed`. Can a reader still report the wrong outcome?

## Replay a partial view

`CompareEvidence` builds a controlled delivery order from the captured spans. The choice of order is deliberate. It keeps the comparison independent of which asynchronous task finishes first.

1. The observer has M7’s move with a lost reply and M8’s confirmed lookup. There is exactly one lookup in this view.
2. `Classify` sees the word `confirmed` in that lookup. Used on the mixed view, it would credit M7 with evidence that belongs to M8.
3. `ForThisRun` selects only M7’s operation identifier, trace identifier and direct parent before calling the same classifier. The lookup disappears. M7 remains unresolved.
4. Add M7’s own lookup. The scoped view can now report confirmation.

```text
M7 | any lookup=confirmed | matching=unknown | after M7 lookup=confirmed
```

The test changes each identifier independently. A different operation, a different trace or a missing parent must leave M7 unknown. The original mixed view shows why the order of arrival alone cannot assign ownership.

## What the trace can support

Recording the three identifiers costs storage on each span and requires the producer to carry them across calls. The direct-parent rule fits this program’s two-level tree. If a retry adds another level, match the documented ancestry and identify individual attempts before applying a rule designed for one lookup.

The listener captures a small set of fields. The marker check rejects an invented private title before printing it. Copying every request field would put that title in the trace. The sentinel detects only one string, so passing the test cannot establish that arbitrary text is safe.

A missing span leaves a gap in the observation. Consult an authoritative receipt before acting on an uncertain booking. The [delayed lookup exercise](Solution.md) lets you replay the missing observation. Each process builds fresh traces and exports nothing.

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build`

![M8’s lookup cannot establish M7’s outcome. Matching the identifiers leaves M7 unknown until its own lookup arrives.](runs/default.png)

<details>
<summary>Read the output as text</summary>

```text
M7  move=reply-lost  lookup=confirmed
M8  move=reply-lost  lookup=confirmed
M7 without the lookup span = unknown
Synthetic private marker rejected.
M7 | any lookup=confirmed | matching=unknown | after M7 lookup=confirmed
```

</details>
