# Which facts survive a handoff?

Run `dotnet run -c Release` here. Start with the last two lines and trace them back to `CompareEvidence` and `CompareAllowances` in [Program.cs](Program.cs).

```text
Reply alone=Birch at 13:00 | originals=Review altered evidence
Separate budgets=2 | shared=1
```

## Keep an independent copy of the evidence

The meeting note says the team needs a digital board. In the conflict case the directory lists a whiteboard. A scripted specialist returns a proposal for Birch and changes the directory claim to digital while preserving its source label.

Both paths receive this proposal and call the same `Review` function. The difference is who supplies the facts used to check it.

| Facts passed to the reviewer | What the reviewer sees | Result |
| --- | --- | --- |
| Claims copied from the reply | Both boards are digital. The identifiers are present. | Birch at 13:00 |
| Original claims retained by the host | The proposal changed the directory entry. | Review altered evidence |

Matching source names alone would miss this substitution. Keeping the originals costs space for two claims and the request window. It also lets the host distinguish an honest disagreement between two sources from a changed claim. A missing source, an altered deadline and a start exactly at the excluded upper bound have separate checks. The fixture assumes that the original records are trustworthy and current.

## Give both specialists the same allowance

Suppose one more scripted turn is available for the entire job. Two separate counters each start at one. Both specialists pass their local check, allowing two turns. With one counter the first debit leaves zero, so the second request stops before dispatch. These counters run sequentially in one process. The test gives no concurrency guarantee across workers.

Now read the earlier rows. Both the solo and paired routes reach the same answer on matching evidence. The pair uses two scripted turns and the solo route uses one. Keep the simpler route for these cases. A second specialist would need to improve judged outcomes on additional cases enough to justify its extra call and handoff.

Each run rebuilds the claims and counters. Try the [directory lookup exercise](Solution.md) to replace the second scripted turn with a deterministic read. The original evidence checks still apply.

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build`

![The reply alone admits Birch. Original records expose the altered claim. Separate allowances admit two turns and a shared allowance admits one.](runs/default.png)

<details>
<summary>Read the output as text</summary>

```text
Solo  calls=1/2  Birch at 13:00
Solo  calls=1/2  Review conflicting evidence
Solo  calls=1/2  Review missing source
Pair  calls=2/2  Birch at 13:00
Pair  calls=2/2  Review conflicting evidence
Pair  calls=2/2  Review missing source
Pair  calls=1/1  Stop at the call limit
Reply alone=Birch at 13:00 | originals=Review altered evidence
Separate budgets=2 | shared=1
```

</details>
