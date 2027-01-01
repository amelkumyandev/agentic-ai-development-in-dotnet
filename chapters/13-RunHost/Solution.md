# A disconnected reader and an elapsed deadline

Keep the competing read, the slot count and the three-event contract unchanged. Change only the signal that stops the slow operation. Predict what the linked token can say, then decide where the host should obtain the reason.

```shell
dotnet run -c Release -- exercise
dotnet run -c Release -- signals
```

## Choose the owner of the clock

[Exercise](Loopback.cs#L19-L29) calls the same host fixture twice per slot limit. The first caller closes after the competing response. The second keeps reading available and triggers the [slow deadline](Loopback.cs#L121-L128) after that same response. Waiting for the handler while the stream is still open prevents disposal from creating a competing cancellation.

[The endpoint](Loopback.cs#L54-L93) links the request, a slow-only deadline and a 20-second guard. A cancelled linked token by itself means Stop in both schedules. The source checks give Disconnect and Deadline respectively. The guard is a test failure. It never earns either answer. The handler returns its permit before publishing the cancellation observation. Only one slow event can precede that observation. A fresh ordinary request must still return events 1, 2 and 3 under a new identifier.

## Try to invalidate the solution

In a disposable copy, assign Reason.Disconnect in the deadline handler. Rebuild and run the exercise. The connected case must fail with Wrong cancellation. Restore Reason.Deadline and run again. If the deadline were shared with normal requests, even a correct label could be followed by a failed recovery.

[Signals](Ownership.cs#L180-L201) supplies all four pairs of flags. With both set, the first matching filter wins. Reporting Both preserves one more fact, but the two flags contain no timestamps. With exactly one set, both policies agree. With neither, the classifier has no cancellation to report.

[Return to the results](Comparison.md)
