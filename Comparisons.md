# Compare the alternatives

Follow a row from the question to the evidence. Open the round first, make your prediction, then try the suggested C# case. The case is a second exercise. The [scoring rules](Contest.md) apply only to the exact prompt in each guide.

The book gives you 21 scored questions, five unscored design labs and **344 C# comparisons**. Each comparison has three recordings. The direct run shows the program’s behavior. The Claude Code and ChatGPT Codex extracts show whether the same behavior appeared in each client’s command result. An intentional failure can be the expected outcome.

## Find a case

The case name opens the direct transcript. Use the project link for setup and the round link for analysis, images and both client extracts. **Choose your answer before opening a transcript.** The introductory project is Round 00.

### Introduction

| Round | Project | Cases | First case | What to check |
| --- | --- | ---: | --- | --- |
| [00](samples/MoveReceipt/Comparison.md) | [MoveReceipt](samples/MoveReceipt/) | 1 | [`compare`](samples/MoveReceipt/runs/compare.txt) | Which status justifies telling the organizer the move succeeded? |

### Part I. From token prediction to agent planning

| Round | Project | Cases | First case | What to check |
| --- | --- | ---: | --- | --- |
| [01](chapters/01-RouteChoice/Comparison.md) | [RouteChoice](chapters/01-RouteChoice/) | 3 | [`routes`](chapters/01-RouteChoice/runs/routes.txt) | How many reads precede a suggestion of Birch at 13:00? |
| [02](chapters/02-PromptWindow/Comparison.md) | [PromptWindow](chapters/02-PromptWindow/) | 7 | [`bounds`](chapters/02-PromptWindow/runs/bounds.txt) | What happens when the request fills the last available slot? |
| [03](chapters/03-RequestReader/Comparison.md) | [RequestReader](chapters/03-RequestReader/) | 11 | [`calibrate`](chapters/03-RequestReader/runs/calibrate.txt) | Does the cutoff chosen during development still beat asking everyone? |
| [04](chapters/04-BoardFinder/Comparison.md) | [BoardFinder](chapters/04-BoardFinder/) | 12 | [`lab`](chapters/04-BoardFinder/runs/lab.txt) | Which plan spares a caller a question on the same seven reads? |

### Part II. Tool contracts, authority and verification

| Round | Project | Cases | First case | What to check |
| --- | --- | ---: | --- | --- |
| [05](chapters/05-RoomTools/Comparison.md) | [RoomTools](chapters/05-RoomTools/) | 12 | [`limits`](chapters/05-RoomTools/runs/limits.txt) | Does a fragment arriving one millisecond late reach the directory? |
| [06](chapters/06-FrameworkRoute/Comparison.md) | [FrameworkRoute](chapters/06-FrameworkRoute/) | 14 | [`deadline`](chapters/06-FrameworkRoute/runs/deadline.txt) | After a six-millisecond attempt, how much time belongs to a retry? |
| [07](chapters/07-DirectoryBridge/Comparison.md) | [DirectoryBridge](chapters/07-DirectoryBridge/) | 17 | [`recall`](chapters/07-DirectoryBridge/runs/recall.txt) | Which request falls out of the shortlist when one more tool appears? |
| [08](chapters/08-ApprovalDesk/Comparison.md) | [ApprovalDesk](chapters/08-ApprovalDesk/) | 19 | [`replay`](chapters/08-ApprovalDesk/runs/replay.txt) | How many writes could leave the booking in Birch? |

### Part III. Retrieval, memory and trust

| Round | Project | Cases | First case | What to check |
| --- | --- | ---: | --- | --- |
| [09](chapters/09-PolicySearch/Comparison.md) | [PolicySearch](chapters/09-PolicySearch/) | 20 | [`relevance`](chapters/09-PolicySearch/runs/relevance.txt) | Can two searches tie on shared IDs and disagree on Video records? |
| [10](chapters/10-ConstraintLedger/Comparison.md) | [ConstraintLedger](chapters/10-ConstraintLedger/) | 20 | [`roots`](chapters/10-ConstraintLedger/runs/roots.txt) | Which two reports count as just one inspection? |
| [11](chapters/11-PreferenceStore/Comparison.md) | [PreferenceStore](chapters/11-PreferenceStore/) | 20 | [`expiry`](chapters/11-PreferenceStore/runs/expiry.txt) | What happens at the exact instant the preference expires? |
| [12](chapters/12-EvidenceBoundary/Comparison.md) | [EvidenceBoundary](chapters/12-EvidenceBoundary/) | 20 | [`query`](chapters/12-EvidenceBoundary/runs/query.txt) | Which third read can establish that D4 left Birch? |

### Part IV. Durable execution and multi-agent coordination

| Round | Project | Cases | First case | What to check |
| --- | --- | ---: | --- | --- |
| [13](chapters/13-RunHost/Comparison.md) | [RunHost](chapters/13-RunHost/) | 20 | [`queue`](chapters/13-RunHost/runs/queue.txt) | Who gets a place when both tenants have work waiting? |
| [14](chapters/14-MoveLedger/Comparison.md) | [MoveLedger](chapters/14-MoveLedger/) | 20 | [`duplicate`](chapters/14-MoveLedger/runs/duplicate.txt) | Does one booking receipt prevent two reminders? |
| [15](chapters/15-ResumeReview/Comparison.md) | [ResumeReview](chapters/15-ResumeReview/) | 20 | [`lease`](chapters/15-ResumeReview/runs/lease.txt) | Whose checkpoint survives when a previous worker resumes? |
| [16](chapters/16-HandoffDesk/Comparison.md) | [HandoffDesk](chapters/16-HandoffDesk/) | 24 | [`resolve`](chapters/16-HandoffDesk/runs/resolve.txt) | Can a second summary settle a disagreement about the same source? |

### Part V. Evaluation, cost and release decisions

| Round | Project | Cases | First case | What to check |
| --- | --- | ---: | --- | --- |
| [17](chapters/17-OutcomeLab/Comparison.md) | [OutcomeLab](chapters/17-OutcomeLab/) | 20 | [`zero`](chapters/17-OutcomeLab/runs/zero.txt) | How many independent trials do a hundred clean rows represent? |
| [18](chapters/18-RunTrace/Comparison.md) | [RunTrace](chapters/18-RunTrace/) | 20 | [`overlap`](chapters/18-RunTrace/runs/overlap.txt) | Can sixteen milliseconds of work finish in ten? |
| [19](chapters/19-AgentLoad/Comparison.md) | [AgentLoad](chapters/19-AgentLoad/) | 20 | [`zero`](chapters/19-AgentLoad/runs/zero.txt) | What can the bill tell you when nobody got a correct answer? |
| [20](chapters/20-ReviewDesk/Comparison.md) | [ReviewDesk](chapters/20-ReviewDesk/) | 24 | [`order`](chapters/20-ReviewDesk/runs/order.txt) | Could a booking match the expected room and still stop the release? |

## Replay one case

From the repository root with PowerShell 7.3 or later and the .NET 11 SDK, prepare Chapter 9 and check the two Video counts.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 9
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Case relevance -Full
```

Replace the chapter number in both lines and the case name in the second. Use `0` for the introduction. A `default` case runs without an application argument. The runner checks the output line by line against the direct transcript in the project’s `Comparison.md`. Rebuild after a code change.

Find the Video row in [Claude Code](chapters/09-PolicySearch/runs/relevance-claude.txt) and [ChatGPT Codex](chapters/09-PolicySearch/runs/relevance-codex.txt). Compare it with the [direct run](chapters/09-PolicySearch/runs/relevance.txt). Read the two search widths inside each recording. The [measurement guide](chapters/09-PolicySearch/Measurements.md) explains why the hit counts differ even with the same denominator.

[Prepare the full suite](AgentRuns.md#reproduce-the-suite) or [try the first design lab](chapters/04-BoardFinder/README.md#part-i-lab-which-caller-gets-the-eighth-read). Save the Chapter 20 starter and the full suite until you have played the last round. The full comparison output includes the tie-break.
