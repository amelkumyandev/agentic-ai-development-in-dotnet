# Chapter 3. Which reply may start a search?

The organizer selected 13:00–14:00 and a digital board on a form. The model returns a whiteboard request for the right hour. Both words are legal. Should the office report that it has no matching room?

Run `dotnet run -c Release` here. In [Program.cs](Program.cs), `Reply` asks the same scripted client for one complete reply. `Compare` gives that reply to three increasingly strict checks. Each surviving query searches the same one-slot inventory. Rerun to restore the cases.

## Hold the reply still

The fields check requires a JSON object with three strings and parseable times. The domain check adds a same-day interval and an allowed board type. The last check compares all three fields with the organizer’s independent confirmation. Each cell gives the decision and the number of searches.

| Reply | Fields only | Add domain checks | Add confirmation |
| --- | --- | --- | --- |
| 13:00–14:00, digital | Found, 1 | Found, 1 | Found, 1 |
| 13:00–12:00, digital | No match, 1 | End must follow start, 0 | End must follow start, 0 |
| 13:00–14:00, whiteboard | No match, 1 | No match, 1 | Confirm request, 0 |
| 13:00–14:00, null board | Clarify board, 0 | Clarify board, 0 | Clarify board, 0 |

## Explain the first differing line

For the reversed interval both time strings parse. The search routine compares the resulting record with a single available slot and finds no match. The user could reasonably hear this as a shortage of rooms. The error was already present before inventory ran. The ordering test in `Validate` catches it while the host still knows which field needs repair.

Change only the board. A valid whiteboard request passes every domain check. The mismatch becomes visible in `Confirm` because the host has a second source of information. Comparing the reply with a second copy of itself would always pass. Correct the proposed board to digital and all three routes find the same slot.

First inspect the null case if a new guard appears to save many reads. It already stopped at the fields check, so neither later check deserves credit for avoiding that call. The earlier examples also distinguish a missing property from an explicit null, reject malformed JSON and defer dated requests to the zone exercise.

## Choose the boundary

For a form with every value already confirmed, search directly from the form. Extraction earns its cost when it reduces typing or proposes missing values. If only free text exists, the independent confirmation used here costs an extra interaction. Ask about the disputed field before treating it as settled. The [chat client interface](https://learn.microsoft.com/en-us/dotnet/ai/ichatclient) lets the example replay replies reproducibly. These cases establish parser and host behavior. They supply no estimate of how often a deployed model reverses times.

## Claude Code vs. ChatGPT Codex · Round 03

The reply proposes a meeting that ends before it starts, so how many searches would you allow?

**Play before looking.** Requests arrive in order. Times are hours. (13,14,digital), (13,13,digital), (13,14,whiteboard), (14,13,digital), (13,14,null). Search only if end exceeds start and the board is known. The organizer confirmed digital. Does the time check catch the substitution (A yes, B no)? Count searches before checking confirmation.

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code | ChatGPT Codex | Required answer |
| --- | --- | --- |
| B 2 | B 2 | B 2 |

The first and third intervals qualify. The third has the wrong board, and the clock cannot detect that substitution.

Each contestant has 4 of 4 points. Award yourself one point only for both the decision and the number. [Play the rounds](../../Contest.md) or check the [recorded answers](../../results/score.png).

</details>

## Reproduce the C# comparison

From the repository root, prepare the [Release build and optional subscription sessions](../../AgentRuns.md). Chapter 3 selects this project. These previews show the instruction before you send it. Add `-Live` only to the last two commands for an actual service request.

```powershell
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 3 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 3 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 3 -Full
```

### Did the search need to run?

Trace the request whose end precedes its start. Checking the fields alone calls inventory once and reports no match, while checking time order identifies the bad interval before the search.

![The two command events agree on 1 case. Trace the request whose end precedes its start. Checking the fields alone calls inventory once and reports no match, while checking time order identifies the bad interval before the search.](runs/paired.png)

If a run reports zero searches, inspect the reason before crediting the interval check. The null board stops at the earlier field check. A valid whiteboard request gets past both checks and still needs an independent confirmation to expose the substitution.

The chapter view above selects actual rows from the complete 30-case run. Open the two records below for each case. The viewer displays the clients’ tool events. Only the separate prediction round earns a point.

<details>
<summary>Claude Code · default · command, result and text</summary>

![Claude Code default result. The reversed interval and substituted board both waste a search. Domain checks catch the reversal. Confirmation catches the board change.](runs/default-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/03-RequestReader] dotnet run -c Release --no-build
{"start":"13:00","end":"14:00","board":"digital"} -> Search
{"start":"13:00","end":"12:00","board":"digital"} -> End must follow start
{"start":"13:00","board":"digital"} -> Missing end
{"start":"13:00","end":null,"board":"digital"} -> Clarify end
{"start":"13:00","end":"14:00","board":"both"} -> Clarify board
{"start":"13:00","end":"14:00","board":"digital","date":"2026-12-30"} -> Ask for zone
incomplete -> Invalid JSON
matched | fields -> Found | searches 1
matched | domain -> Found | searches 1
matched | confirmed -> Found | searches 1
reversed | fields -> No match | searches 1
reversed | domain -> End must follow start | searches 0
reversed | confirmed -> End must follow start | searches 0
wrong board | fields -> No match | searches 1
wrong board | domain -> No match | searches 1
wrong board | confirmed -> Confirm request | searches 0
unknown | fields -> Clarify board | searches 0
unknown | domain -> Clarify board | searches 0
unknown | confirmed -> Clarify board | searches 0
Exit 0
03/default PASS Reversed times | fields 1 search | domain 0 searches
```

</details>

<details>
<summary>ChatGPT Codex · default · command, result and text</summary>

![ChatGPT Codex default result. The reversed interval and substituted board both waste a search. Domain checks catch the reversal. Confirmation catches the board change.](runs/default-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/03-RequestReader] dotnet run -c Release --no-build
{"start":"13:00","end":"14:00","board":"digital"} -> Search
{"start":"13:00","end":"12:00","board":"digital"} -> End must follow start
{"start":"13:00","board":"digital"} -> Missing end
{"start":"13:00","end":null,"board":"digital"} -> Clarify end
{"start":"13:00","end":"14:00","board":"both"} -> Clarify board
{"start":"13:00","end":"14:00","board":"digital","date":"2026-12-30"} -> Ask for zone
incomplete -> Invalid JSON
matched | fields -> Found | searches 1
matched | domain -> Found | searches 1
matched | confirmed -> Found | searches 1
reversed | fields -> No match | searches 1
reversed | domain -> End must follow start | searches 0
reversed | confirmed -> End must follow start | searches 0
wrong board | fields -> No match | searches 1
wrong board | domain -> No match | searches 1
wrong board | confirmed -> Confirm request | searches 0
unknown | fields -> Clarify board | searches 0
unknown | domain -> Clarify board | searches 0
unknown | confirmed -> Clarify board | searches 0
Exit 0
03/default PASS Reversed times | fields 1 search | domain 0 searches
```

</details>

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build`

![The reversed interval and substituted board both waste a search. Domain checks catch the reversal. Confirmation catches the board change.](runs/default.png)

<details>
<summary>Read the output as text</summary>

```text
{"start":"13:00","end":"14:00","board":"digital"} -> Search
{"start":"13:00","end":"12:00","board":"digital"} -> End must follow start
{"start":"13:00","board":"digital"} -> Missing end
{"start":"13:00","end":null,"board":"digital"} -> Clarify end
{"start":"13:00","end":"14:00","board":"both"} -> Clarify board
{"start":"13:00","end":"14:00","board":"digital","date":"2026-12-30"} -> Ask for zone
incomplete -> Invalid JSON
matched | fields -> Found | searches 1
matched | domain -> Found | searches 1
matched | confirmed -> Found | searches 1
reversed | fields -> No match | searches 1
reversed | domain -> End must follow start | searches 0
reversed | confirmed -> End must follow start | searches 0
wrong board | fields -> No match | searches 1
wrong board | domain -> No match | searches 1
wrong board | confirmed -> Confirm request | searches 0
unknown | fields -> Clarify board | searches 0
unknown | domain -> Clarify board | searches 0
unknown | confirmed -> Clarify board | searches 0
```

</details>
