# Agentic AI Development in .NET

Companion examples for *Agentic AI Development in .NET*. Each of the 20 chapters has an independent C# project. The [introduction](samples/MoveReceipt/) has a separate example about a booking whose reply was lost.

Start with [RouteChoice](chapters/01-RouteChoice/) to decide when a workflow is enough. Try [BoardFinder](chapters/04-BoardFinder/) for an agent loop or [MoveLedger](chapters/14-MoveLedger/) for a lost reply. Every program checks its own results and exits with an error if a check fails.

## Claude Code vs. ChatGPT Codex

[Play the 21 prediction rounds](Contest.md) against Claude Code (Opus 5.6) and ChatGPT Codex (GPT-6.3 Astra). Each client received the questions in one batch with `high` effort requested. Keep your own score. The last design lab asks whether two correct bookings justify a release.

A separate set of 344 C# comparisons earns no points. [Run the same commands through both clients](AgentRuns.md) or reproduce the results locally without a subscription. Each guide pairs the screenshots with text so you can compare the decision and its consequences line by line.

## Run one chapter

Install the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0). The solution targets `net11.0` and C# 15. The root [global.json](global.json) selects SDK 11.0.101 or a later patch in the same feature band. The introductory project also preserves its exact SDK selection when run inside its own folder.

```sh
git clone https://github.com/amelkumyandev/agentic-ai-development-in-dotnet.git
cd agentic-ai-development-in-dotnet
dotnet run --project chapters/01-RouteChoice -c Release
```

To try another chapter, replace `chapters/01-RouteChoice` with its folder below. You can also open [AgenticAI.slnx](AgenticAI.slnx) in your editor and select one project. Each folder contains a short guide, an executable example and a change to try. You do not need to finish any other chapter first.

## Compare both paths

Each project includes a comparison guide with the decision, runnable alternatives, captured output and conditions that change the choice. Start with the [directory of comparisons](Comparisons.md). Run a Release build first if you use a command with `--no-build` from a screenshot. The screenshots show the book’s Windows viewer displaying recorded output from direct runs and client command events. Use the paired view for a quick comparison or expand one case for the command and its full output.

## What runs locally

The programs use synthetic data. Scripted replies make tool choices reproducible and let you inspect the host’s response to a bad request. They do not measure model quality. No model key, booking account or paid service is required. The initial restore needs NuGet access for Chapters 2, 3, 6, 7, 8, 10 and 11. Their package versions are recorded in project and lock files. Before the full suite or the Chapter 5 publish comparison, run [Verify.ps1](Verify.ps1) from the repository root. It prepares the trimmed executable and can require runtime and linker packs on the first run.

Chapter 6 runs Microsoft Agent Framework with a scripted chat client. Chapter 7 starts its own local Model Context Protocol server. Chapter 8 includes SQLite experiments. Its optional SQL Server comparison and the full transcript runner require Windows with SQL Server Express LocalDB. See [the portable route](chapters/08-ApprovalDesk/README.md) for the other eighteen cases. Chapter 9 compares a full scan with a small local graph. See [timing and recall](chapters/09-PolicySearch/Measurements.md) for the workload and limitations. Chapter 10 uses the same local tokenizer as Chapter 2 to check a fixed input limit. Chapter 11 starts a second process to read saved preferences. Its optional SQL Server temporal case also uses LocalDB. [Run nineteen cases without SQL Server](chapters/11-PreferenceStore/README.md). Chapter 13 opens a temporary loopback port for its local ASP.NET Core service and client. Chapter 19 uses invented prices and times for an accounting exercise.

## Part I. From token prediction to agent planning

| Chapter | Project | Try it |
| --- | --- | --- |
| 1. When a workflow is enough | [RouteChoice](chapters/01-RouteChoice/) | Choose the earliest suitable room or ask which board the team used. |
| 2. What a language model sees | [PromptWindow](chapters/02-PromptWindow/) | Keep required instructions when a prompt outgrows its token allowance. |
| 3. From a chat response to a C# value | [RequestReader](chapters/03-RequestReader/) | Read a structured reply and reject an impossible time window. |
| 4. Build a bounded agent loop | [BoardFinder](chapters/04-BoardFinder/) | Follow a note to its source, then answer, ask or stop within budget. |

## Part II. Tool contracts, authority and verification

| Chapter | Project | Try it |
| --- | --- | --- |
| 5. Tools as C# contracts | [RoomTools](chapters/05-RoomTools/) | Reject an invalid room lookup before the directory sees it. |
| 6. The same task in Microsoft Agent Framework | [FrameworkRoute](chapters/06-FrameworkRoute/) | Run a scripted room search through a framework agent and inspect its calls. |
| 7. Connect a tool through the Model Context Protocol | [DirectoryBridge](chapters/07-DirectoryBridge/) | Discover and invoke a local directory tool through an MCP client. |
| 8. Approval for one specific action | [ApprovalDesk](chapters/08-ApprovalDesk/) | Compare a matching approval with a modified or expired proposal. |

## Part III. Retrieval, memory and trust

| Chapter | Project | Try it |
| --- | --- | --- |
| 9. Retrieve evidence the user may see | [PolicySearch](chapters/09-PolicySearch/) | Rank policy passages and exclude evidence outside the caller’s scope. |
| 10. How context drifts during a run | [ConstraintLedger](chapters/10-ConstraintLedger/) | Detect a missing deadline and restore it before the next search. |
| 11. Memory across sessions | [PreferenceStore](chapters/11-PreferenceStore/) | Reload a preference for its owner and test isolation after expiry. |
| 12. When a document gives the agent an order | [EvidenceBoundary](chapters/12-EvidenceBoundary/) | Let the host read a room note while preventing an unauthorized action. |

## Part IV. Durable execution and multi-agent coordination

| Chapter | Project | Try it |
| --- | --- | --- |
| 13. Hosting a run in ASP.NET Core | [RunHost](chapters/13-RunHost/) | Follow a request from the local client to the service and cancel a read. |
| 14. A write whose reply was lost | [MoveLedger](chapters/14-MoveLedger/) | Look up M7 after a lost reply and count the committed moves. |
| 15. Resume a long-running workflow | [ResumeReview](chapters/15-ResumeReview/) | Resume from saved state and reconcile the move before doing more work. |
| 16. When a second agent helps | [HandoffDesk](chapters/16-HandoffDesk/) | Resolve a supported handoff and stop when two sources disagree. |

## Part V. Evaluation, cost and release decisions

| Chapter | Project | Try it |
| --- | --- | --- |
| 17. Evaluate the whole task | [OutcomeLab](chapters/17-OutcomeLab/) | Score the answer and the resulting calendar independently. |
| 18. Investigate a failed run | [RunTrace](chapters/18-RunTrace/) | Follow one operation through interleaved work without logging meeting text. |
| 19. What a correct outcome costs | [AgentLoad](chapters/19-AgentLoad/) | Count failed attempts in a cost comparison using fictional prices. |
| 20. Release the scheduling assistant | [ReviewDesk](chapters/20-ReviewDesk/) | Check the release decision and recover an outstanding operation. |

## Verify the examples

Build all 21 projects with the .NET CLI.

```sh
dotnet restore AgenticAI.slnx --locked-mode
dotnet build AgenticAI.slnx -c Release --no-restore
```

With PowerShell 7, [Verify.ps1](Verify.ps1) restores, builds and runs all projects or just the requested chapter. Use chapter 0 for the introduction. The optional `-NoRestore` switch reuses a completed restore.

```powershell
./Verify.ps1
./Verify.ps1 -Chapter 7
```

Repeat a program to start a fresh case. The projects do not share mutable state. Each example demonstrates the specific behavior described in its guide. Live model trials, cloud deployments and performance measurements are separate from these checks.
