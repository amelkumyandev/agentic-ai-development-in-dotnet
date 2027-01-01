# What survives a rollback?

Run `dotnet run -c Release` in this folder. [Program.cs](Program.cs) checks two decisions. First, should the candidate planner be released? Then, if the booking service has committed and the reply disappears, what must the replacement host remember?

## Test the candidate against the full request

The organizer wants the earliest room with a digital board inside the requested window. Oak at 14:00 meets the equipment and time restrictions. Birch at 13:00 meets them earlier.

```text
Oak | fits=True | earliest=False
```

`CompareSelection` applies both predicates to the same candidate. A feasibility check lets Oak through. A comparison with the expected earliest slot blocks the release. The shadow planner reads the same directory as the original and has no access to the booking service. This buys a safe comparison at the cost of running a second planner and maintaining a trustworthy expected outcome.

The separate approval check protects the write itself. Approval for Birch never authorizes Oak, even though Oak fits. The test verifies zero writes after the host rejects the changed proposal.

## Keep the operation identity

The corrected plan submits M7. The service records the move once and loses the reply. Two replacement hosts now examine the same service. Both disable new writes. Only the pending queue changes.

| Queue supplied at rollback | Next observation | What the host can conclude |
| --- | --- | --- |
| Fresh, empty queue | No operation identifier | The worker has no local work. |
| Original queue holding M7 | Receipt matches M7 and its target | The approved move committed. |

```text
New queue=Idle | retained queue=Confirmed | writes=1
```

`Idle` is accurate about the empty queue. It says nothing about the calendar. Keeping the pending operation lets the host find the receipt, clear M7 and return to idle on its next check. M8 has no receipt and stays pending. Disabling new writes alone could never supply either missing fact.

Keeping pending work across releases requires compatible state and a way to reconcile old operations. Here the queue and service survive a host replacement in memory. A process restart discards both and resets the demonstration. The [retry exercise](Solution.md) checks a different guard by retrying while the original host still has permission to write.

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build`

![A fresh queue reports idle. Retaining M7 confirms one write after rollback. M8 remains pending because it has no receipt.](runs/default.png)

<details>
<summary>Read the output as text</summary>

```text
Shadow selected Oak. Release blocked. No writes.
Oak | fits=True | earliest=False
M7 pending. Reply lost after commit.
New queue=Idle | retained queue=Confirmed | writes=1
M7 confirmed after rollback. Birch at 13:00. One receipt.
M8 remains pending for review.
```

</details>

## The last release gate

Try the [question](Final.txt) before opening the [counter](Finish.cs). Read the first event in the history BACDEFGH. Birch was written before approval, although both bookings end in the requested rooms. ABCDEFGH leaves the same rooms and passes the ordering checks. The eight distinct events have 40,320 possible orders. Requiring three independent pairs in the specified direction leaves 5,040. The program assigns each event a position once per permutation and keeps only positions satisfying all the stated inequalities.

`dotnet run -c Release --no-build -- finish`

```text
Final bookings alone | accepted 5040
Also check order | accepted 192
Exactly one late receipt among legal histories | 70
```

The order check rejects 4,848 histories that a final snapshot accepts. Requiring both receipts by the freeze would go too far. A receipt can arrive after a permitted write. Exact enumeration works here because eight events fit into a small search. With a longer trace, check the relevant pairs in the observed history. The result depends on whether the recorder captured every event in its true order.
