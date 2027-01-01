# Run one experiment with Codex and Claude Code

A coding tool can tell you that every check passed even if its command never ran. We saw a quieter version of this failure in the first Codex attempt. The client exited with zero after reporting an approval failure. The C# process had produced no output. Counting that exit alone would have credited a run that never happened.

We repeated the request with automatic review in an isolated checkout. The completed command produced the original 29 results. Claude Code independently ran the same command. The [comparison index](Comparisons.md) leads to the screenshots and text for each case, including both sides of every C# comparison.

## Establish a local answer first

Use a fresh copy of the public examples, the .NET 11 SDK and PowerShell 7.3 or later. Run these commands from the repository root. Only the restore needs package access. Rebuild after a source change. The comparison command deliberately uses the existing Release binaries.

```powershell
dotnet restore AgenticAI.slnx --locked-mode
dotnet build AgenticAI.slnx -c Release --no-restore
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 2 -Case bounds -Full
```

At 12 positions the strict and inclusive checks both drop the example. At 13 the strict check drops it and the inclusive check keeps it. If you end your test at 12, you have equal results and no evidence about the boundary.

Omit `-Case bounds` for all seven Chapter 2 cases. Before running Chapter 5 or the full suite, also run `pwsh -NoProfile -File Verify.ps1 -Chapter 5` once to prepare the trimmed child. Repeat after code changes. Omit both selectors for the introduction and all 20 chapters. A complete run also needs SQL Server Express LocalDB on Windows for Chapter 8. [Prepare the SQL case or use the portable route](chapters/08-ApprovalDesk/README.md). Chapter 0 selects the introduction. The [case list](tools/cases.json) maps each mode to a project. The [local runner](tools/Run-Comparisons.ps1) starts each C# program, reads its complete output and checks it against the transcript in that project. It stops at the first mismatch, unexpected error stream, nonzero exit or per-case timeout of 60 seconds. The compact rows select values from the observed output. Use `-Full` to inspect every line.

## Preview the identical task

```powershell
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 2 -Case bounds -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 2 -Case bounds -Full
```

Both commands print the request and stop. The last line is the exact command you can also give to either coding tool in a session rooted at this checkout.

## Run through each subscription

Use this optional route only in a clean checkout with synthetic data. Each live invocation runs the selected comparisons locally and asks one external service to run the same command. The request, workspace context and tool output can reach the service. Keep secrets, private files and account details out of the workspace. Check the selected account and allowance first. Stop before exceeding your allowance. No subscription is needed for the direct run.

The tested Windows clients used ChatGPT sign-in for Codex and a Claude Pro sign-in for Claude Code. The [launcher](tools/Invoke-BookAgent.ps1) checks the sign-in and refuses common API key and gateway overrides. It requests automatic review for Codex in the workspace sandbox. This permits reviewed operations beyond a single command. The Claude Code invocation offers Bash, allows the requested command, rejects other permission prompts and sets three turns and a one-dollar CLI budget parameter. These controls differ. The two runs have the same synthetic application permissions. Neither wrapper is a security boundary. The budget parameter is not a subscription price or a guarantee about billing.

```powershell
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 2 -Case bounds -Full -Live
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 2 -Case bounds -Full -Live
```

Interrupt a run with Ctrl+C. Check for a remaining task in the client before repeating it. The prompt requests a five-minute foreground timeout. It does not impose a deadline on the client or network. If a large response is truncated, select one case at a time. If the client cannot run the command, keep that failure visible and use the direct command to isolate the problem. Each program constructs fresh fixtures. Discard the temporary checkout after use. The launcher keeps command events in memory and prints checked program output.

## Read the evidence

The [event reader](tools/Read-BookRun.ps1) requires a completed Codex command or a matching Claude Code Bash request and successful tool result. An assistant’s final sentence cannot supply either. It compares actual tool output to a separate local execution. It accepts Windows or Unix line endings and final line terminators. Chapter 13 assigns new request identifiers. We map those identifiers in order of first appearance so changing which request owns an event still fails. All other data, including the order of the lines, must agree. An unfamiliar event format can require review even when the underlying program works.

In each chapter guide the paired image shows the case summaries. Expand each tool’s capture for its full command output and text. The screenshots show the book’s Windows viewer reading actual command events from the two clients. The Codex event includes a process exit code. The Claude Code event supplies the tool result and error status. The C# exit lines inside both captures come from the runner. A batch can therefore pass even when a deliberately weak policy made the wrong decision.

## Conditions of the recorded run

On 1 January 2027 both clients ran `pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full` from a checkout of revision `5e696f659f2e10295705d244528ea6d9822b4d99`. Each tool returned 30 matching comparisons across 21 projects. We checked every line against a direct execution, including both paths in the release lab. The earlier 29-case run and the separate Chapter 2 boundary check also passed through both clients. The question and answer scripts are separate from the evidence for the C# commands.

| Setting | Observed value |
| --- | --- |
| Local environment | Windows x64, PowerShell 7.7.0, SDK 11.0.101, net11.0, C# 15, .NET 11.0.1, Release |
| Codex | CLI 0.180.0-alpha.5.1, ephemeral run, automatic review. The command event did not identify the model build. |
| Claude Code | CLI 2.1.335, reported model `claude-opus-5-5`, Pro session. The provider build and serving region were unavailable. |
| Controls | Identical task text, fixture, program, case order and assertions. Different client shells and permission handling. |
| Scope | Local C# execution with synthetic inputs. The two coding agents launched the program. Neither supplied the scheduling decisions. |

Compare the same case down the page to test the effect of a recommendation. Compare it across clients to test reproducibility. If both clients reproduce a wrong expectation, the transcript check can still pass. Keep a separate requirement, such as the organizer’s confirmed deadline, against which to judge the outcome.

## Chapter 3 after the expansion

On 1 January 2027 we ran all 11 [RequestReader comparisons](chapters/03-RequestReader/Comparison.md) from revision `a3c1ca22cbdd4c56d02a44f2db8c63ce7bf4b74f` with the same environment and client versions as above. The complete local suite now has 40 cases. The expanded paired run covers Chapter 3 alone.

```powershell
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 3 -Full
```

On the first attempt Claude Code proposed piping the result to `tail -n 5`. The command was blocked. Five lines would have hidden most of the checks. We clarified for both tools that the command must run unmodified, with the complete output retained in the tool event. We repeated both runs. The Codex outer shell omitted its optional profile switch. The inner PowerShell command above was identical. The reader accepts either outer wrapper and still rejects a changed inner command. Both completed events matched the direct run on all 11 cases. The prediction score in Round 03 is a separate test.

## Chapter 4 and the first design lab

On 1 January 2027 we ran the 12 [BoardFinder comparisons](chapters/04-BoardFinder/Comparison.md) from revision `950bc75bd6911245fe1c8910d977599cf5d4123a` with the client versions and environment above. Both clients received the same prompt in the isolated checkout. Each completed the following command once.

```powershell
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 4 -Full
```

Both complete events matched the direct transcript, including the failed search at beam width one and the unsupported proposal under blind calendar reuse. The controls are deliberately synthetic. Neither coding tool chose a room. The existing Round 04 prediction is scored separately. This chapter replaces one earlier case with twelve, bringing the local suite at that point to 51 comparisons. The recorded runs cover different batches.

## Chapter 5 and the published executable

On 1 January 2027 we prepared [RoomTools](chapters/05-RoomTools/README.md) at `45cc228cca3502da24da374a848f4c9d1c63ffd5` with `pwsh -NoProfile -File Verify.ps1 -Chapter 5`. The win-x64 child used self-contained full trimming. Claude Code Pro 2.1.335 (claude-opus-5-5) and ChatGPT Codex CLI 0.180.0-alpha.5.1 received the same prompt in the isolated checkout. The Codex event did not identify a model build.

```powershell
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 5 -Full
```

A separate Codex request to read the runner script was blocked by policy. The command above completed once in each client. Both full outputs matched the direct execution on all 12 comparisons, including the lost digit and the read before a second JSON value. The [screenshots](chapters/05-RoomTools/Comparison.md) show the verified command events in the Windows viewer. The programs chose the test inputs. The clients earned no points for executing them. This batch replaces the original single Chapter 5 case and brings the local suite to 62. Earlier chapter runs retain their original totals.

## Chapter 6 and the cost of a retry

On 1 January 2027 Claude Code Pro 2.1.335 (claude-opus-5-5) and ChatGPT Codex CLI 0.180.0-alpha.5.1 ran the same 14 [FrameworkRoute comparisons](chapters/06-FrameworkRoute/Comparison.md). The application used Microsoft.Agents.AI 1.29.0 and Microsoft.Extensions.AI 11.0.1 with local scripts. The Codex event did not name a model build.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 6
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
```

The first command prepares the project. The second is the shared task. On the first pass both clients matched the runner, including an incorrect summary for the exercise. A two-word row label shifted the fields. The underlying output showed three chat calls for either read budget. We corrected the field selection, used a clean checkout of `d88ad91fad2116b287766827f438250850c2793d` and repeated the direct and both client runs. Only that summary changed. A separate Codex request to inspect the runner was blocked on the first pass. The comparison command itself completed in both passes.

The final screenshots show the verified command events in a Windows viewer. Both complete outputs matched the direct run. One logical turn caused two simulated sends with the outer quota. Moving the quota inside the retry stopped the second send. This tests the host and its measurement points. There is no model ranking or new prediction point. The 14 cases replace one earlier case, bringing the local total to 75.

## Chapter 7 and the read after cancellation

On 1 January 2027 both subscription clients ran [DirectoryBridge](chapters/07-DirectoryBridge/Comparison.md) from revision `838d7e1c9ba7705cfcd102e220dc4674f2753279` in the same prepared local checkout. Claude Code Pro 2.1.335 reported claude-opus-5-5. The ChatGPT Codex CLI 0.180.0-alpha.5.1 event omitted a model build. The prompts were identical. The host used PowerShell 7.7.0, Windows x64, SDK 11.0.101, C# 15 and .NET 11.0.1 Release.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 7
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
```

Each client executed the second command once. Both recorded tool events matched the full direct output for 17 cases. The viewer shows those events. The canceled wait and propagated cancellation both returned Late. The child recorded one read and zero reads respectively with the controlled ordering. The HTTP endpoint and grant records are local simulations. No hosted model selected a room or tool. The 17 cases replace one earlier case and bring the local suite to 91. Only the separate prediction counts toward the score.

## Chapter 8 and the version that Alex approved

On 1 January 2027 Claude Code Pro 2.1.335 (claude-opus-5-5) and ChatGPT Codex CLI 0.180.0-alpha.5.1 ran [ApprovalDesk](chapters/08-ApprovalDesk/Comparison.md) at revision `f02ba545be1e52d92a04fc57ab8551f0c5ce3923`. The Codex event did not identify a model build. Each client received the same prompt in the prepared checkout. The host used Windows x64, PowerShell 7.7.0, SDK 11.0.101, C# 15, .NET 11.0.1 Release and SQL Server Express LocalDB 17.0.4025.3.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 8
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
```

The first command prepares the project. Both clients executed the second command once. The two tool events matched all 19 direct results. The Windows viewer shows the captured events. Both runs kept Oak after the tracked write detected a changed SQL Server rowversion. The Part II lab uses fixed vectors and scripted revisions. The clients ran the experiment and the separate prediction earns the points. The 19 cases replace one earlier case and bring the suite to 109.

## Chapter 9 and the passage that never arrived

On 1 January 2027 Claude Code Pro 2.1.335 (claude-opus-5-5) and ChatGPT Codex CLI 0.180.0-alpha.5.1 each ran [PolicySearch](chapters/09-PolicySearch/Comparison.md) at `bd9fd8c400f9726a0f9f37eec4d3383047c75726`. The Codex event did not identify a model build. The two clients received the same prompt in a clean, prepared checkout. The host used Windows x64, PowerShell 7.7.0, SDK 11.0.101, C# 15 and .NET 11.0.1 Release.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 9
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
```

The first command prepares the project. Both clients executed the second command once. The Windows viewer shows recorded tool output. All twenty cases matched the direct run, including the IDs delivered to a simulated recipient and the conflicting reports found on the final read. The effort case times the same three search paths and checks each result. Its transcript contains invariant counts. [Observed latency](chapters/09-PolicySearch/Measurements.md) comes from five separate local launches. No hosted search or model ranks the documents. Running the tests earns no prediction point. These twenty cases replace the earlier single case and bring the suite to 128.

## Chapter 10 and the missing deadline

On 1 January 2027 Claude Code Pro 2.1.335 (claude-opus-5-5) and ChatGPT Codex CLI 0.180.0-alpha.5.1 each ran [ConstraintLedger](chapters/10-ConstraintLedger/Comparison.md) from the same isolated checkout at `4dc93409ed28d3c26685dbdeeada8f7bfac55288`. The Codex event did not identify the model. Each client reproduced the twenty direct results, including the unchanged correction at three input positions and the broken chain after withdrawing I1.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 10
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
```

The host ran the first command to prepare the checkout. Both clients received identical instructions for the second command. Both clients completed the requested command exactly once. The Codex client also reported an unsupported PowerShell snapshot and a separate attempt to inspect the runner script that its sandbox rejected. That extra read did not run. The single completed comparison command exited 0 and its complete output matched the direct run.

The Windows viewer shows recorded command events, with a full transcript for each case. The local tokenizer counts only the final question and evidence text. The C# readers and summaries are scripted. These checks cannot rank either client’s ability to summarize a conversation. Round 10 uses the earlier predictions and awards no points for executing code.

## Chapter 11 and the preference that survived deletion

On 1 January 2027 Claude Code Pro 2.1.335 (claude-opus-5-5) and ChatGPT Codex CLI 0.180.0-alpha.5.1 each ran [PreferenceStore](chapters/11-PreferenceStore/Comparison.md) from the same isolated checkout at `8b6cf00b4a31fbc2c40649b0a7d4d7e6afcc6bf5`. The Codex event did not identify the model. Each client reproduced the twenty direct results, including a child process reading the saved preference, the SQL Server temporal query and an obsolete save arriving after deletion.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 11
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
```

The host ran the first command to prepare the checkout. Both clients received identical instructions for the second command. Claude Code completed the command on its first attempt. Two Codex turns stopped before execution over the requested timeout. A third turn with the same prompt completed the command. Codex also reported that a PowerShell snapshot was unavailable and its sandbox blocked two attempts to inspect the runner script. Neither read ran. Each client executed the requested comparison command once, with exit 0.

The Windows viewer shows recorded command events, with a full transcript for each case. The C# readers use local, synthetic records. These checks cannot tell us what either client remembers about its users. Round 11 uses the earlier predictions and awards no points for executing code.
