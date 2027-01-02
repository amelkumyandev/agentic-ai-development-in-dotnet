# A disconnected reader and an elapsed deadline

Keep the competing read, the slot count and the three-event contract unchanged. Change only the signal that stops the slow operation. Predict what the linked token can say, then decide where the host should obtain the reason.

```shell
dotnet run -c Release -- exercise
dotnet run -c Release -- signals
```

## Choose the owner of the clock

[Exercise](Loopback.cs#L19-L29) repeats two schedules at each slot limit. In both, let the competing request finish first. In the disconnect trial, dispose the slow response **before** waiting for the server. Otherwise the server is still waiting for the disconnect. In the deadline trial, [trigger the slow deadline](Loopback.cs#L121-L128) and wait **inside** the response block. Disposing first could introduce a second signal.

[The endpoint](Loopback.cs#L54-L93) links the request, a slow-only deadline and a 20-second guard. The linked token says `Stop` in both schedules. The source checks report `Disconnect` or `Deadline`. If the guard fires the test fails. The handler returns its permit before reporting cancellation.

| Capacity | Competing request under either cause | Last slow event | Recovery on the same host |
| --- | --- | --- | --- |
| Two slots | HTTP 200, three events | 1 Reading | New ID, events 1, 2, 3 |
| One slot | HTTP 429, empty body | 1 Reading | New ID, events 1, 2, 3 |

With two slots a leak could still leave room for the recovery request. With one, a lost permit would block it. The [Claude Code](runs/exercise-claude.txt) and [ChatGPT Codex](runs/exercise-codex.txt) summaries give both causes and recovery. [CheckOverlap](Comparison.cs) asserts the competing status in each trial.

## Try to invalidate the solution

In a disposable copy, assign Reason.Disconnect in the deadline handler. Rebuild and run the exercise. The connected case must fail with Wrong cancellation. Restore Reason.Deadline and run again. If the deadline were shared with normal requests, even a correct label could be followed by a failed recovery.

[Signals](Ownership.cs#L180-L201) supplies four pairs of flags in memory. The single-signal controls agree. With neither set, both classifiers return `Neither`. With both set, checking the caller first yields `Caller`, while keeping both flags yields `Both`. This case supplies no timestamps. Either signal could have arrived first.

[Return to the results](Comparison.md)

[Chapter 13 project](README.md) · [Recorded comparisons](Comparison.md) · [All projects](../../README.md)
