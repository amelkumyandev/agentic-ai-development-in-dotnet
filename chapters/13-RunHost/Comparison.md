# What happens to a second reader?

A caller has received the first event of a slow room lookup. A second caller asks for an ordinary lookup. Suppose the downstream directory allows only one active read. Where does the second request stop?

Run the checks from this project directory.

```sh
dotnet run -c Release
```

## Hold the first call open

[Program.cs](Program.cs) starts two independent loopback hosts in succession. Both stream the same events. The only configuration change is the number of available slots. The caller waits for the slow stream’s first event before issuing its next request, so no sleep or timing guess is needed.

[Comparison.cs](Comparison.cs) checks the competing HTTP response before the first caller disconnects. The two-slot run omits the tighter one-read limit. It still has a finite ceiling so the example only needs two callers.

| Slots | Competing response | Events in that response | After the slow reader disconnects |
| --- | --- | --- | --- |
| Two | 200 | Reading, Found Birch, Read complete | A fresh read completes |
| One | 429 | None | A fresh read completes |

The two-slot run completes a second read while the first remains active. If the downstream service permits one, the host has already admitted more work than it should. In the one-slot run the immediate attempt to acquire capacity fails. The handler returns before emitting any progress. That protects the slot limit at the cost of turning away useful work. If two simultaneous reads are affordable, the second run is unnecessarily restrictive.

## Verify recovery

Closing the unfinished response triggers the cancellation check. The slow operation waits on a token linked to the request and the test deadline. The handler releases capacity in its cleanup block and reports whether cancellation happened after exactly one event. The caller then checks that a new read starts at event one with a different run ID and finishes in order. IDs vary between runs.

A refusal alone would also pass a test against a permanently stuck host. The subsequent successful request rules that out in the single-slot case. A fresh process resets the host, port and slot counter. The 20-second guard limits a stalled test. The worked exercise checks the difference between an elapsed tool deadline and a disconnected reader.

These are admission and recovery checks under a chosen overlap. They establish no throughput target, cross-host limit or fairness guarantee. A waiting queue would need a separate bound and tests for requests abandoned while waiting.

[Project guide](README.md)    [Worked exercise](Solution.md)

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build`

![Two slots allow three events for the competing reader. One slot returns 429. A fresh read completes after cancellation.](runs/default.png)

<details>
<summary>Read the output as text</summary>

```text
Two slots | second request 200 | 3 events
Closing the slow reader.
Read cancelled. Capacity released.
8a1b3c75961d461ba99d559db21ee748 1 Reading
8a1b3c75961d461ba99d559db21ee748 2 Found Birch
8a1b3c75961d461ba99d559db21ee748 3 Read complete
One slot | second request 429 | 0 events
Closing the slow reader.
Read cancelled. Capacity released.
a9d44f6195ec46f3bf7a486577368240 1 Reading
a9d44f6195ec46f3bf7a486577368240 2 Found Birch
a9d44f6195ec46f3bf7a486577368240 3 Read complete
```

</details>
