# Run one experiment with Claude Code and ChatGPT Codex

Both clients report `PASS`. One of the C# policies just threw away an example that fit. Can you spot the mistake before the summary line?

| What you want to do | Where to start | Sends a model request? |
| --- | --- | --- |
| Predict a decision before a reveal | [Contest](Contest.md) | No |
| Inspect the published screenshots and text | [Comparison directory](Comparisons.md) | No |
| Test the C# program against its transcript | [Local replay](AgentRuns.md#establish-a-local-answer-first) | No |
| Inspect the model choice and command | [Preview](AgentRuns.md#preview-the-request) | No |
| Ask a coding client to execute the command again | [Subscription run](AgentRuns.md#run-through-each-subscription) | Yes, with `-Live` |

A model label on a recording describes the client that launched the command. The local scheduling program uses the same synthetic inputs in all three runs. Only the [prediction sheets](Contest.md) contribute points.

## Establish a local answer first

Use a fresh checkout, the .NET 11 SDK and PowerShell 7.3 or later. From the repository root, prepare Chapter 2 and run one comparison. The first restore needs package access. No model subscription is required.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 2
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 2 -Case bounds -Full
```

Look at the last two rows in the [direct output](chapters/02-PromptWindow/runs/bounds.txt).

```text
   12   Drop         Drop
   13   Drop         Keep
```

Stop at 12 slots and the policies agree. At 13, the example fits exactly. The strict test still drops it. The inclusive test keeps it. Both [Claude Code](chapters/02-PromptWindow/runs/bounds-claude.txt) and [ChatGPT Codex](chapters/02-PromptWindow/runs/bounds-codex.txt) reproduced that split. A passing check means the example exposed the expected difference. Which behavior belongs in your application depends on whether the limit includes the last slot.

## Reproduce the suite

Omit `-Case bounds` from the replay command for all seven [Chapter 2 comparisons](chapters/02-PromptWindow/Comparison.md). Use `-Chapter 0` for the introduction. All 344 comparisons in the [case list](tools/cases.json) matched their documented outputs in the direct run across 21 projects. The recorded protocol groups them by chapter, one command per client per chapter. A case screenshot shows its part of that command.

**Before the full run**, enter all your predictions. The Chapter 20 starter shows the recovery decision. The full comparison output also gives away the [tie-break](chapters/20-ReviewDesk/Final.txt). To play one chapter at a time, keep `-Chapter` on both commands.

```powershell
pwsh -NoProfile -File Verify.ps1
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
```

[Verify.ps1](Verify.ps1) restores locked dependencies, builds Release, runs each starter and prepares and tests the self-contained trimmed executable for [Chapter 5](chapters/05-RoomTools/README.md). The second command runs every comparison locally in one pass. For the recorded batch size, add `-Chapter N` and substitute a number from 0 through 20. Rebuild after editing source. The [runner](tools/Run-Comparisons.ps1) uses `dotnet run -c Release --no-build` so an old binary can pass a check against an old transcript.

The full suite requires Windows and SQL Server Express LocalDB. Chapter 8 uses a temporary table. Chapter 11 needs permission to create and drop a disposable temporal database. With no LocalDB, follow the portable instructions for [Chapter 8](chapters/08-ApprovalDesk/README.md) and [Chapter 11](chapters/11-PreferenceStore/README.md). Chapter 13 needs a loopback port. The [Chapter 9 timing study](chapters/09-PolicySearch/Measurements.md) uses separate launches. Time spent waiting for a client has no part in those measurements.

## Preview the request

```powershell
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 2 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 2 -Full
```

Run these from the repository root. Both previews stop after printing the selected model, requested effort and task. The last line is the same command in each. The prompt asks for one execution, with no extra commands or output filters. The client may poll the same running process. To narrow both previews to the boundary example, add `-Case bounds`.

## Run through each subscription

Use a clean, disposable checkout containing only public examples and synthetic data. Live requests can send the prompt, workspace context and command output to the selected service. Keep secrets and private files out of the checkout. Check the account, client permissions and remaining allowance first. The [launcher](tools/Invoke-BookAgent.ps1) checks sign-in and rejects common API key and gateway overrides. Each `-Live` invocation first runs a local reference, then requests one client execution.

```powershell
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 2 -Full -Live
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 2 -Full -Live
```

* **Claude Code** gets Bash with the requested command allowed, `dontAsk` permissions, strict MCP configuration, three turns, `--no-session-persistence` and `--max-budget-usd 1`. That last option is a CLI budget setting. Check your plan separately for charges and usage limits.
* **ChatGPT Codex** runs with `--ignore-user-config --no-read-memories --no-subagents --json --approve-for-me`. Automatic review can allow operations beyond the requested command. The run is **non-ephemeral** so the model check can read the matching local session record. Discarding the checkout leaves that session history in place.

The launchers depend on the clients’ permission systems. Inspect those settings before using them. Ctrl+C interrupts a run. Check for a remaining task before repeating it. The prompt requests up to 300 seconds where a timeout is available. The client and network can take longer. If a subscription reaches its limit, stop and wait until the allowance returns. Do not switch billing routes. Keep failures separate from completed attempts.

## Check the evidence

1. The local runner locates the documented command in the project’s `Comparison.md` and checks the child’s output against its first text transcript. It stops on a mismatch, standard error, a nonzero exit or a 60-second limit per child. With `-Full` you can inspect every line behind a `PASS` summary.
2. The [event reader](tools/Read-BookRun.ps1) pairs one Claude Code Bash request with a successful `tool_result` by ID and checks its output and error fields. For Codex it pairs the start and completion of one `command_execution` by ID and command and checks for exit zero. It checks the requested command and successful completion of the client turn. A chat reply alone earns no credit.
3. The reader compares the command output with the direct run in order. It allows Windows or Unix line endings and trailing line breaks. [Chapter 13](chapters/13-RunHost/Comparison.md) generates fresh request IDs. Replacing each ID by its order of first appearance preserves which events belong together. Reusing one ID for both requests still fails.
4. The [model check](tools/Confirm-BookModel.ps1) checks the client metadata separately. A missing session, an unexpected model or an unfamiliar event layout leaves the result unverified. If a capture is cut short, run a single case and label it separately.

The [chapter guides](Comparisons.md) show screenshots from the book’s Windows viewer. It displays direct output and extracts from the clients’ recorded command events. Each picture has a text equivalent. A paired view compares summaries. Expand the individual captures for the command, output and result. The inner `Exit 0` comes from the local runner. The public extracts omit private session logs.

## Where to look for a wrong decision

Choose a row, predict the difference and inspect the two paths before reading the clients’ summaries. For example, add `-Chapter 8 -Case replay -Full` to the local runner to see how a second write can leave the same room on the calendar.

| Guide and case | What to check |
| --- | --- |
| [3 · `default`](chapters/03-RequestReader/Comparison.md) | Did reversed meeting times trigger a search? |
| [4 · `cancel`](chapters/04-BoardFinder/Comparison.md) | Did the host read the board after cancellation? |
| [5 · `limits`](chapters/05-RoomTools/Comparison.md) | Did a reply one millisecond late still count as a match? |
| [6 · `default`](chapters/06-FrameworkRoute/Comparison.md) | Did opening another session restore the read allowance? |
| [7 · `result`](chapters/07-DirectoryBridge/Comparison.md) | Did the host accept a stale reply? |
| [8 · `replay`](chapters/08-ApprovalDesk/Comparison.md) | Compare write counts for the second attempt at Birch. |
| [9 · `judge`](chapters/09-PolicySearch/Comparison.md) | Does retrieving the expected policy establish support for the claim? |
| [10 · `revision`](chapters/10-ConstraintLedger/Comparison.md) | Which instruction survives when an old revision arrives last? |
| [11 · `expiry`](chapters/11-PreferenceStore/Comparison.md) | At the exact expiry time, can a saved preference still choose the board? |

For Chapters 12–20, the [comparison directory](Comparisons.md) links to a first transcript for each project, including the two conflicting sources, the resumed worker, the cost denominator and the early write.

## Reading the Chapter 9 summary

Try `-Chapter 9 -Case relevance -Full` after building PolicySearch. In [the client summary](chapters/09-PolicySearch/runs/relevance-claude.txt), `Video recall 5/5 | topic 8/7` compares widths 10 and 40. The two fives each mean **five of ten** reference IDs. Eight and seven count records tagged Video. The [direct output](chapters/09-PolicySearch/runs/relevance.txt) gives the column headings. Check [the other client](chapters/09-PolicySearch/runs/relevance-codex.txt) before deciding which difference came from the search. [Count the shared IDs yourself](chapters/09-PolicySearch/Measurements.md#count-the-ids-by-hand).

## Would you catch a different model?

Try the [introduction](samples/MoveReceipt/Comparison.md). In the first row each client reports `ReportMoved` and `PauseForReview`. Hide the client names. Which program output lets you identify the model? We tested this by changing copies of the records in memory after the run.

| Change to the recorded evidence | Command, exit and transcript | Model check |
| --- | --- | --- |
| Keep the two original records | Both pass | Both pass |
| Remove the Claude Code usage field | Pass | Cannot confirm Opus 5.6 |
| Give Codex a thread ID with no matching local session | Pass | Cannot confirm GPT-6.3 Astra |

A matching command still tells you what the C# program did. Attaching a model name requires separate evidence. The [model checker](tools/Confirm-BookModel.ps1) stops the comparison if that evidence is missing.

## Recorded outcomes

The first complete run covered 166 cases. The current 344 comparisons retain 156 cases from the introduction through Chapter 11. We replaced the ten earlier cases for Chapters 12–20 with 188 cases. Each revised chapter ran directly and through both clients against the source linked below.

| Chapter | Tested project revision | Current cases |
| --- | --- | ---: |
| 12 | [EvidenceBoundary](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/30a79173d357e4e39e7ecc86824cedb103385104/chapters/12-EvidenceBoundary) | 20 |
| 13 | [RunHost](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/6a3a51eed3d8ab37490ea35922ba92a7d80ff381/chapters/13-RunHost) | 20 |
| 14 | [MoveLedger](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/9cd98edda45f35a5e813cf3b1a940b764e10c11a/chapters/14-MoveLedger) | 20 |
| 15 | [ResumeReview](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/59d16d35da59099a10739324980c0e124e92bb98/chapters/15-ResumeReview) | 20 |
| 16 | [HandoffDesk](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/876de629f1287fcb7716c37d842273a730b746bb/chapters/16-HandoffDesk) | 24 |
| 17 | [OutcomeLab](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/047348c725557bb50bfc33a657870b2a24a57031/chapters/17-OutcomeLab) | 20 |
| 18 | [RunTrace](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/fb68512a136b9c60a31748f6d18cdd02ebcf89b5/chapters/18-RunTrace) | 20 |
| 19 | [AgentLoad](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/1b00fe91e8a853ae7565ca6a55c580aaece18724/chapters/19-AgentLoad) | 20 |
| 20 | [ReviewDesk](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/403e494f5079ebd485d98866827d3722bb3ba070/chapters/20-ReviewDesk) | 24 |

Both clients matched all 344 direct results, including the deliberately wrong paths. The Chapter 13 HTTP check compares identifier relationships across the three recordings. In Chapters 5 and 8 the Codex sandbox also blocked an attempt to read the runner script. Those denials appear in the client diagnostics outside the command events. Each requested comparison still ran once.

## What the model labels establish

The 1 January 2027 experiment used Windows x64, PowerShell 7.7.0, SDK 11.0.101, `net11.0`, C# 15, .NET 11.0.1 and Release builds. For the original run, the [tested revision](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/d5d04c0f9747ceef63d06aef2acead2dfcf3d993) fixes the C# source, manifest, local runner, questions and key. Use the launchers in this checkout for the model selections below.

| Client and sign-in | Requested model | Evidence for the label |
| --- | --- | --- |
| Claude Code 2.1.335, Claude Pro | Opus 5.6, `claude-opus-5-6` | The initialization event, assistant messages and sole model in the usage record agreed. |
| ChatGPT Codex CLI 0.180.0-alpha.5.1, ChatGPT | GPT-6.3 Astra, `gpt-6.3-astra` | The local thread and turn metadata agreed on model and effort. |

Both clients received an explicit `high` effort request. Claude Code also emitted an `unrecognized_model` warning on its own error stream. The matching client records support the model label. They leave the effort actually applied by the service unverified. The Codex command event lacks a model field. The public checker follows the thread ID to one matching local session under `CODEX_HOME/sessions`, checks the turn context for `high` and rejects recorded model changes or reroutes.

Both clients could take the same scheduling questions and execute the same PowerShell command through subscription sign-in. That gives us a common task. Client instructions, tool permissions and sampling can differ. Equal effort labels establish neither equal computation nor a fixed backend snapshot. The 344 deterministic comparisons check reproducibility. Only the separate [21 prediction rounds](Contest.md) affect the contest score.
