# Agentic AI Development in .NET

At 12:07 an organizer asks to move a 15:00 meeting. Birch is available at 13:00. The organizer approves the move, but the reply never arrives. Can the scheduling assistant tell everyone to go to Birch?

Start with the [opening question](samples/MoveReceipt/Comparison.md), or choose any of the **20 independent C# projects** below. Each chapter has a runnable example, a comparison with recorded results and a separate worked solution. The [introduction](samples/MoveReceipt/) is a twenty-first project. All the teaching cases use synthetic data and run without a model account.

## Claude Code vs. ChatGPT Codex

[Play the contest](Contest.md) against Claude Code (Opus 5.6) and ChatGPT Codex (GPT-6.3 Astra). Record your decision and count before opening each answer. Round 00 and Chapters 1–20 give you 21 chances to score. The five design labs let you try a change of your own. They carry no points.

The [344 C# comparisons](Comparisons.md) answer a different question. Did each client run the same program and reproduce the recorded effects? A check can pass precisely because it caught a bad move. See [how the model labels were verified and what remains unknown](AgentRuns.md#what-the-model-labels-establish).

**Playing blind?** Enter each prediction before running that chapter. The full verification script runs the Chapter 20 starter. The full comparison runner also prints the tie-break counts. Save both full runs until you have made your picks.

## Run one chapter

Install the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0). The solution targets `net11.0` and C# 15. The root [global.json](global.json) selects SDK 11.0.101 or a later patch in the same feature band. The introductory project also preserves its exact SDK selection when run inside its own folder.

```sh
git clone https://github.com/amelkumyandev/agentic-ai-development-in-dotnet.git
cd agentic-ai-development-in-dotnet
dotnet run --project chapters/01-RouteChoice -c Release -- starter
```

To try another chapter, replace `chapters/01-RouteChoice` with its folder below and omit `-- starter`. In Chapter 1, omitting the argument runs every stage, including the prediction study. You can also open [AgenticAI.slnx](AgenticAI.slnx) in your editor and select one project. Each folder contains a short guide, an executable example and a change to try. You do not need to finish any other chapter first.

## Check a decision

1. In the [comparison directory](Comparisons.md), pick a case. Predict the answer **and** an observable effect, such as the number of calendar writes.
2. Run the command in that project’s directory. For a command with `--no-build`, first build the same project in Release. Rerun after a fresh build if you change the code.
3. Compare the direct output with the two client recordings. The paired images show selected lines. Expand a case to see the full transcript from each client. The screenshots come from a Windows viewer of recorded command events.
4. Try the exercise before opening its solution. Keep changes in a disposable copy so that you can restore the original and check the result again.

For a guided replay, [run one boundary test](AgentRuns.md#establish-a-local-answer-first) from the repository root. You can inspect both clients’ recorded results without sending a request.

The book links listings to the revision used for the original runs so the line numbers stay fixed. Use the guides on `main` for the latest explanations, including [how to count matching policy IDs](chapters/09-PolicySearch/Measurements.md#count-the-ids-by-hand).

## What to prepare

| Project or route | Local requirement |
| --- | --- |
| [Introduction](samples/MoveReceipt/global.json) | Running inside the project directory selects SDK 11.0.101 exactly. |
| Chapters 2, 3, 6–8, 10, 11 and 14–18 | Restore the packages in the project lock files from the local cache or an available NuGet source. |
| [Chapter 5](chapters/05-RoomTools/) | `Verify.ps1 -Chapter 5` also prepares the trimmed, self-contained executable. The first publish can download runtime and linker packs. |
| [Chapter 8](chapters/08-ApprovalDesk/) and [Chapter 11](chapters/11-PreferenceStore/) | The two `sql` cases require Windows and SQL Server Express LocalDB. The `portable` modes cover the other 18 and 19 cases respectively. Chapter 11’s SQL experiment creates and drops a disposable database. |
| [Chapter 13](chapters/13-RunHost/) | The project opens a temporary loopback port for the local ASP.NET Core client and service. |
| [Full local replay](AgentRuns.md#reproduce-the-suite) | Use PowerShell 7.3 or later, complete the Release builds and meet the requirements above. No subscription is needed. |

The [Chapter 9 measurements](chapters/09-PolicySearch/Measurements.md) compare search latency with the number of reference IDs recovered. [Chapter 19](chapters/19-AgentLoad/) uses invented prices and times to teach accounting. Neither experiment measures the cost or speed of the two coding clients.

## Part I. From token prediction to agent planning

| Chapter | Project | Try it |
| --- | --- | --- |
| 1. When a workflow is enough | [RouteChoice](chapters/01-RouteChoice/) | Choose the earliest suitable room or ask which board the team used. |
| 2. What a language model sees | [PromptWindow](chapters/02-PromptWindow/) | Keep required instructions when a prompt outgrows its token allowance. |
| 3. From a chat response to a C# value | [RequestReader](chapters/03-RequestReader/) | Read a structured reply and reject an impossible time window. |
| 4. Build a bounded agent loop | [BoardFinder](chapters/04-BoardFinder/) | Follow a note to its source, then answer, ask or stop within budget. |

[Design lab I](chapters/04-BoardFinder/README.md#part-i-lab-which-caller-gets-the-eighth-read)  Allocate one extra read across four callers. Which question could you spare someone?

## Part II. Tool contracts, authority and verification

| Chapter | Project | Try it |
| --- | --- | --- |
| 5. Tools as C# contracts | [RoomTools](chapters/05-RoomTools/) | Reject an invalid room lookup before the directory sees it. |
| 6. The same task in Microsoft Agent Framework | [FrameworkRoute](chapters/06-FrameworkRoute/) | Run a scripted room search through a framework agent and inspect its calls. |
| 7. Connect a tool through the Model Context Protocol | [DirectoryBridge](chapters/07-DirectoryBridge/) | Discover and invoke a local directory tool through an MCP client. |
| 8. Approval for one specific action | [ApprovalDesk](chapters/08-ApprovalDesk/) | Compare a matching approval with a modified or expired proposal. |

[Design lab II](chapters/08-ApprovalDesk/README.md#delegation-and-part-ii-lab)  Audit two shortlists. Would the same people be ready to move?

## Part III. Retrieval, memory and trust

| Chapter | Project | Try it |
| --- | --- | --- |
| 9. Retrieve evidence the user may see | [PolicySearch](chapters/09-PolicySearch/) | Rank policy passages and exclude evidence outside the caller’s scope. |
| 10. How context drifts during a run | [ConstraintLedger](chapters/10-ConstraintLedger/) | Detect a missing deadline and restore it before the next search. |
| 11. Memory across sessions | [PreferenceStore](chapters/11-PreferenceStore/) | Reload a preference for its owner and test isolation after expiry. |
| 12. When a document gives the agent an order | [EvidenceBoundary](chapters/12-EvidenceBoundary/) | Let the host read a room note while preventing an unauthorized action. |

[Design lab III](chapters/12-EvidenceBoundary/README.md#design-lab-iii)  Answer two callers. Which record deserves the last read in each search?

## Part IV. Durable execution and multi-agent coordination

| Chapter | Project | Try it |
| --- | --- | --- |
| 13. Hosting a run in ASP.NET Core | [RunHost](chapters/13-RunHost/) | Follow a request from the local client to the service and cancel a read. |
| 14. A write whose reply was lost | [MoveLedger](chapters/14-MoveLedger/) | Look up M7 after a lost reply and count the committed moves. |
| 15. Resume a long-running workflow | [ResumeReview](chapters/15-ResumeReview/) | Resume from saved state and reconcile the move before doing more work. |
| 16. When a second agent helps | [HandoffDesk](chapters/16-HandoffDesk/) | Resolve a supported handoff and stop when two sources disagree. |

[Design lab IV](chapters/16-HandoffDesk/README.md#design-lab-iv-parallel-agents-competing-for-one-call)  Hand off the night shift. Can the next worker spend the remaining call?

## Part V. Evaluation, cost and release decisions

| Chapter | Project | Try it |
| --- | --- | --- |
| 17. Evaluate the whole task | [OutcomeLab](chapters/17-OutcomeLab/) | Score the answer and the resulting calendar independently. |
| 18. Investigate a failed run | [RunTrace](chapters/18-RunTrace/) | Follow one operation through interleaved work without logging meeting text. |
| 19. What a correct outcome costs | [AgentLoad](chapters/19-AgentLoad/) | Count failed attempts in a cost comparison using fictional prices. |
| 20. Release the scheduling assistant | [ReviewDesk](chapters/20-ReviewDesk/) | Check the release decision and recover an outstanding operation. |

[Design lab V](chapters/20-ReviewDesk/README.md#design-lab-v-a-release-test-that-catches-unsafe-success)  Write a release decision. What would make it safe to reopen writes?

## Verify the examples

Build all 21 projects with the .NET CLI.

```sh
dotnet restore AgenticAI.slnx --locked-mode
dotnet build AgenticAI.slnx -c Release --no-restore
```

From the repository root, [Verify.ps1](Verify.ps1) restores the selected projects, builds them in Release and runs their starters. Choose the first command for Chapter 7, or the second for the full set. Use `-Chapter 0` for the introduction. The optional `-NoRestore` switch reuses a completed build restore. Chapter 5 still performs a separate publish restore.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 7
pwsh -NoProfile -File Verify.ps1
```

The starter checks establish a working build. To compare every output line with the book’s transcripts, follow the [full replay instructions](AgentRuns.md#reproduce-the-suite). For a new live run, read the [subscription precautions](AgentRuns.md#run-through-each-subscription) first.
