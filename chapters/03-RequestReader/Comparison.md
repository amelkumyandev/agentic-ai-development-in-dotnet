# Chapter 3. Which reply may start a search?

[Chapter 3 project](README.md) · [Worked solution](Solution.md) · [Scoring rules](../../Contest.md)

## Claude Code vs. ChatGPT Codex · Round 03

Draw two columns, one for requests that pass the interval and board checks and one for requests that also match the organizer’s choice. Which column does the round ask you to count?

**Play before looking.** Requests arrive in order. Times are hours. (13,14,digital), (13,13,digital), (13,14,whiteboard), (14,13,digital), (13,14,null). Search only if end exceeds start and the board is known. The organizer confirmed digital. Does the time check catch the substitution (A yes, B no)? Count searches before checking confirmation.

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code ‒ Opus 5.6 | ChatGPT Codex ‒ GPT-6.3 Astra | Required answer |
| --- | --- | --- |
| B 2 | B 2 | B 2 |

The first and third intervals qualify. The third has the wrong board, and the clock cannot detect that substitution.

Claude Code has 4 of 4 points. ChatGPT Codex has 4 of 4 points. Keep a separate score for yourself. Award yourself one point only if both the decision and the number match. The [contest rules and recorded sheets](../../Contest.md) explain how to check your answers.

</details>

## Replay the organizer’s request

The organizer selected 13:00–14:00 and a digital board on a form. The scripted client returns a whiteboard request for the right hour. Both board types are legal. Should the office report that it has no matching room?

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

## Reproduce the C# comparison

Use PowerShell 7.3 or later at the repository root. The first command prepares the Release build and runs the starter. The second runs the comparisons locally. The last two preview the separate subscription requests. Review [the setup and limits](../../AgentRuns.md) before adding `-Live` to either preview.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 3
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 3 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 3 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 3 -Full
```

The [tested project](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/d5d04c0f9747ceef63d06aef2acead2dfcf3d993/chapters/03-RequestReader) ran on Windows x64 with SDK 11.0.101, net11.0, .NET 11.0.1 and C# 15. Run individual commands in this project folder. Start a new process to reset the fixture.

This project uses Microsoft.Extensions.AI.Abstractions 11.1.0. The [field and date checks](WindowReader.cs), [boundary cases](BoundaryCases.cs), [chat experiments](Exchange.cs), [grammar and evidence](Decoding.cs) and [threshold study](Calibration.cs) all reset on each run.

### What the two clients ran

[Model identifiers and limits](../../AgentRuns.md#what-the-model-labels-establish) · [All comparisons](../../Comparisons.md)

Claude Code ‒ Opus 5.6 (client 2.1.335) and ChatGPT Codex ‒ GPT-6.3 Astra (client 0.180.0-alpha.5.1) each ran the same chapter command. We explicitly selected `high` effort in both clients. The shared label cannot establish equal reasoning budgets. The application uses local test data. A successful run earns no prediction points.

The Windows viewer shows recorded command events. Paired views select one result per case. The direct and client captures below include the full case output. A pass means the program reproduced the expected behavior, including deliberate failures. If a result differs, compare the command and exit status first, then find the first output line that diverges.

![Both clients reproduce the boundary and dispatch checks.](runs/paired.png)

*Both clients · first group* · [Read both client results as text](runs/paired.txt)

![Both clients reproduce the advanced studies and final cases.](runs/paired-advanced.png)

*Both clients · advanced cases* · [Read both client results as text](runs/paired-advanced.txt)

## Three gates before inventory

Check both the answer and the counter. A room shortage and a bad request have different repairs. Confirming every field adds a turn if the host has no independent form.

`dotnet run -c Release --no-build`

![The reversed interval triggers a search under field checks alone. The time check saves that call. A substituted board survives until confirmation.](runs/default.png)

*Direct run · default · exit 0* · [Command and result](runs/default.txt)

<details>
<summary>Direct execution and transcript</summary>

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

<details>
<summary>Claude Code ‒ Opus 5.6 · default · command, result and text</summary>

![Claude Code ‒ Opus 5.6. The reversed interval triggers a search under field checks alone. The time check saves that call. A substituted board survives until confirmation.](runs/default-claude.png)

*Claude Code ‒ Opus 5.6 · default · exit 0* · [Command and result](runs/default-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 3 -Full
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
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · default · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. The reversed interval triggers a search under field checks alone. The time check saves that call. A substituted board survives until confirmation.](runs/default-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · default · exit 0* · [Command and result](runs/default-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 3 -Full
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

## What the client actually received

The ordinary request has one label. A newline in a user message creates a second textual label. Role metadata survives without guessing at boundaries. Keeping the message objects costs some structure. A flat display is fine for a person reading a log. The same fixture also shows that requesting a schema changes the options while the supplied answer stays fixed.

`dotnet run -c Release --no-build -- messages`

![A quoted label raises the text count to two. Exactly one message has the system role.](runs/messages.png)

*Direct run · messages · exit 0* · [Command and result](runs/messages.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Plain | system labels=1 | system messages=1
Quoted | system labels=2 | system messages=1
JSON schema=False | named schema=window_v1 | same text=True
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · messages · command, result and text</summary>

![Claude Code ‒ Opus 5.6. A quoted label raises the text count to two. Exactly one message has the system role.](runs/messages-claude.png)

*Claude Code ‒ Opus 5.6 · messages · exit 0* · [Command and result](runs/messages-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 3 -Full
[chapters/03-RequestReader] dotnet run -c Release --no-build -- messages
Plain | system labels=1 | system messages=1
Quoted | system labels=2 | system messages=1
JSON schema=False | named schema=window_v1 | same text=True
Exit 0
03/messages PASS Quoted | system labels=2 | system messages=1
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · messages · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. A quoted label raises the text count to two. Exactly one message has the system role.](runs/messages-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · messages · exit 0* · [Command and result](runs/messages-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 3 -Full
[chapters/03-RequestReader] dotnet run -c Release --no-build -- messages
Plain | system labels=1 | system messages=1
Quoted | system labels=2 | system messages=1
JSON schema=False | named schema=window_v1 | same text=True
Exit 0
03/messages PASS Quoted | system labels=2 | system messages=1
```

</details>

## Which spelling survives the clock conversion?

The second end overwrites noon when duplicates are allowed. A permissive reader ignores reserve. Reading a 12-hour clock accepts a different notation. Compare one relaxation at a time. Only the final two rows stop after parsing. Their round-trip comparison rejects an alternate midnight spelling at the price of an extra formatting operation. A tolerant display importer can choose differently.

`dotnet run -c Release --no-build -- fields`

![Last-wins parsing accepts a duplicate and permissive binding accepts an extra member. On .NET 11.0.1 the exact parser reads 24:00 as 00:00.](runs/fields.png)

*Direct run · fields · exit 0* · [Command and result](runs/fields.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
canonical | LastWins Search | strict Search
duplicate | LastWins Search | strict Invalid JSON
canonical | Extras Search | strict Search
extra | Extras Search | strict Unknown field
canonical | LooseClock Search | strict Search
12-hour | LooseClock Search | strict Use HH:mm
00:00 | exact 00:00 | canonical Parsed
24:00 | exact 00:00 | canonical Use HH:mm
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · fields · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Last-wins parsing accepts a duplicate and permissive binding accepts an extra member. On .NET 11.0.1 the exact parser reads 24:00 as 00:00.](runs/fields-claude.png)

*Claude Code ‒ Opus 5.6 · fields · exit 0* · [Command and result](runs/fields-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 3 -Full
[chapters/03-RequestReader] dotnet run -c Release --no-build -- fields
canonical | LastWins Search | strict Search
duplicate | LastWins Search | strict Invalid JSON
canonical | Extras Search | strict Search
extra | Extras Search | strict Unknown field
canonical | LooseClock Search | strict Search
12-hour | LooseClock Search | strict Use HH:mm
00:00 | exact 00:00 | canonical Parsed
24:00 | exact 00:00 | canonical Use HH:mm
Exit 0
03/fields PASS 24:00 | exact 00:00 | canonical Use HH:mm
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · fields · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Last-wins parsing accepts a duplicate and permissive binding accepts an extra member. On .NET 11.0.1 the exact parser reads 24:00 as 00:00.](runs/fields-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · fields · exit 0* · [Command and result](runs/fields-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 3 -Full
[chapters/03-RequestReader] dotnet run -c Release --no-build -- fields
canonical | LastWins Search | strict Search
duplicate | LastWins Search | strict Invalid JSON
canonical | Extras Search | strict Search
extra | Extras Search | strict Unknown field
canonical | LooseClock Search | strict Search
12-hour | LooseClock Search | strict Use HH:mm
00:00 | exact 00:00 | canonical Parsed
24:00 | exact 00:00 | canonical Use HH:mm
Exit 0
03/fields PASS 24:00 | exact 00:00 | canonical Use HH:mm
```

</details>

## Two ways to lose an end time

A nullable end is enough if the recovery action is identical. The document reader preserves why the value is missing. The copied record is equal by value. A default union has neither case payload, so the switch must give that state an explicit outcome.

`dotnet run -c Release --no-build -- values`

![A nullable projection collapses absent and null. The decision keeps separate reasons. A default union produces no query.](runs/values.png)

*Direct run · values · exit 0* · [Command and result](runs/values.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
present | nullable 14:00 | decision Search
absent | nullable null | decision Missing end
null | nullable null | decision Clarify end
Copy | same reference False | record equal True
Default union | No decision | no query
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · values · command, result and text</summary>

![Claude Code ‒ Opus 5.6. A nullable projection collapses absent and null. The decision keeps separate reasons. A default union produces no query.](runs/values-claude.png)

*Claude Code ‒ Opus 5.6 · values · exit 0* · [Command and result](runs/values-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 3 -Full
[chapters/03-RequestReader] dotnet run -c Release --no-build -- values
present | nullable 14:00 | decision Search
absent | nullable null | decision Missing end
null | nullable null | decision Clarify end
Copy | same reference False | record equal True
Default union | No decision | no query
Exit 0
03/values PASS Absent null / Missing end | null null / Clarify end
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · values · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. A nullable projection collapses absent and null. The decision keeps separate reasons. A default union produces no query.](runs/values-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · values · exit 0* · [Command and result](runs/values-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 3 -Full
[chapters/03-RequestReader] dotnet run -c Release --no-build -- values
present | nullable 14:00 | decision Search
absent | nullable null | decision Missing end
null | nullable null | decision Clarify end
Copy | same reference False | record equal True
Default union | No decision | no query
Exit 0
03/values PASS Absent null / Missing end | null null / Clarify end
```

</details>

## Stop before consuming a plausible answer

The fixture uses its own refusal marker. The reason and the content are both checked. Ignoring cancellation yields a reply in both schedules. Forwarding it before dispatch avoids a call. During a wait, one call is already counted. The counter cannot establish that a remote service stopped.

`dotnet run -c Release --no-build -- completion`

![Refusal, length and filtering all accompany readable text. Passing cancellation before dispatch prevents the call.](runs/completion.png)

*Direct run · completion · exit 0* · [Command and result](runs/completion.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Complete | text=14:00 | checked=14:00
Refusal | text=14:00 | checked=Refused
Length | text=14:00 | checked=Incomplete
Cut JSON | text=Bad JSON | checked=Incomplete
Filter | text=14:00 | checked=Filtered
No reason | text=14:00 | checked=Incomplete
Before | ignore=Reply calls=1 | pass=Cancelled calls=0
During | ignore=Reply calls=1 | pass=Cancelled calls=1
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · completion · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Refusal, length and filtering all accompany readable text. Passing cancellation before dispatch prevents the call.](runs/completion-claude.png)

*Claude Code ‒ Opus 5.6 · completion · exit 0* · [Command and result](runs/completion-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 3 -Full
[chapters/03-RequestReader] dotnet run -c Release --no-build -- completion
Complete | text=14:00 | checked=14:00
Refusal | text=14:00 | checked=Refused
Length | text=14:00 | checked=Incomplete
Cut JSON | text=Bad JSON | checked=Incomplete
Filter | text=14:00 | checked=Filtered
No reason | text=14:00 | checked=Incomplete
Before | ignore=Reply calls=1 | pass=Cancelled calls=0
During | ignore=Reply calls=1 | pass=Cancelled calls=1
Exit 0
03/completion PASS Refusal | text=14:00 | checked=Refused | before calls=1 vs calls=0
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · completion · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Refusal, length and filtering all accompany readable text. Passing cancellation before dispatch prevents the call.](runs/completion-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · completion · exit 0* · [Command and result](runs/completion-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 3 -Full
[chapters/03-RequestReader] dotnet run -c Release --no-build -- completion
Complete | text=14:00 | checked=14:00
Refusal | text=14:00 | checked=Refused
Length | text=14:00 | checked=Incomplete
Cut JSON | text=Bad JSON | checked=Incomplete
Filter | text=14:00 | checked=Filtered
No reason | text=14:00 | checked=Incomplete
Before | ignore=Reply calls=1 | pass=Cancelled calls=0
During | ignore=Reply calls=1 | pass=Cancelled calls=1
Exit 0
03/completion PASS Refusal | text=14:00 | checked=Refused | before calls=1 vs calls=0
```

</details>

## Can the recording answer this turn?

A full key catches edits made without bumping a label. Raw schema text also makes harmless whitespace cost a miss. The shorter key is valid for a single frozen configuration. The saved response is in memory and this study issues only one client call.

`dotnet run -c Release --no-build -- replay`

![An input-only key reuses an old reply after prompt or schema changes. The complete key misses.](runs/replay.png)

*Direct run · replay · exit 0* · [Command and result](runs/replay.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Same | input=14:00 | versioned=14:00
Prompt version | input=14:00 | versioned=Miss
Schema name | input=14:00 | versioned=Miss
Prompt body | input=14:00 | versioned=Miss
Schema body | input=14:00 | versioned=Miss
New input | input=Miss | versioned=Miss
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · replay · command, result and text</summary>

![Claude Code ‒ Opus 5.6. An input-only key reuses an old reply after prompt or schema changes. The complete key misses.](runs/replay-claude.png)

*Claude Code ‒ Opus 5.6 · replay · exit 0* · [Command and result](runs/replay-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 3 -Full
[chapters/03-RequestReader] dotnet run -c Release --no-build -- replay
Same | input=14:00 | versioned=14:00
Prompt version | input=14:00 | versioned=Miss
Schema name | input=14:00 | versioned=Miss
Prompt body | input=14:00 | versioned=Miss
Schema body | input=14:00 | versioned=Miss
New input | input=Miss | versioned=Miss
Exit 0
03/replay PASS Prompt body | input=14:00 | versioned=Miss
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · replay · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. An input-only key reuses an old reply after prompt or schema changes. The complete key misses.](runs/replay-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · replay · exit 0* · [Command and result](runs/replay-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 3 -Full
[chapters/03-RequestReader] dotnet run -c Release --no-build -- replay
Same | input=14:00 | versioned=14:00
Prompt version | input=14:00 | versioned=Miss
Schema name | input=14:00 | versioned=Miss
Prompt body | input=14:00 | versioned=Miss
Schema body | input=14:00 | versioned=Miss
New input | input=Miss | versioned=Miss
Exit 0
03/replay PASS Prompt body | input=14:00 | versioned=Miss
```

</details>

## When a good first character hides a bad token

The local language admits just three compact objects. It tests every split of each legal form. Scanning a short list is easy to audit here. A large grammar needs a different representation. This example makes no claim about a provider’s implementation.

`dotnet run -c Release --no-build -- grammar`

![The first character check accepts an extra exclamation mark. The complete-token check rejects it and premature termination.](runs/grammar.png)

*Direct run · grammar · exit 0* · [Command and result](runs/grammar.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
{"room":" + B"} | first=True whole=True
{"room":" + B"}! | first=True whole=False
{"room":" + X | first=False whole=False
{"room": + nu | first=True whole=True
{"room":nu + ll} | first=True whole=True
{"room":nu + <end> | first=True whole=False
{"room":null} + <end> | first=True whole=True
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · grammar · command, result and text</summary>

![Claude Code ‒ Opus 5.6. The first character check accepts an extra exclamation mark. The complete-token check rejects it and premature termination.](runs/grammar-claude.png)

*Claude Code ‒ Opus 5.6 · grammar · exit 0* · [Command and result](runs/grammar-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 3 -Full
[chapters/03-RequestReader] dotnet run -c Release --no-build -- grammar
{"room":" + B"} | first=True whole=True
{"room":" + B"}! | first=True whole=False
{"room":" + X | first=False whole=False
{"room": + nu | first=True whole=True
{"room":nu + ll} | first=True whole=True
{"room":nu + <end> | first=True whole=False
{"room":null} + <end> | first=True whole=True
Exit 0
03/grammar PASS {"room":" + B"}! | first=True whole=False
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · grammar · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. The first character check accepts an extra exclamation mark. The complete-token check rejects it and premature termination.](runs/grammar-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · grammar · exit 0* · [Command and result](runs/grammar-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 3 -Full
[chapters/03-RequestReader] dotnet run -c Release --no-build -- grammar
{"room":" + B"} | first=True whole=True
{"room":" + B"}! | first=True whole=False
{"room":" + X | first=False whole=False
{"room": + nu | first=True whole=True
{"room":nu + ll} | first=True whole=True
{"room":nu + <end> | first=True whole=False
{"room":null} + <end> | first=True whole=True
Exit 0
03/grammar PASS {"room":" + B"}! | first=True whole=False
```

</details>

## Can a perfect parse rate hide bad evidence?

Only the choice set changes. The fixed scorer overvalues asking for N2. Removing both hidden codes makes even a lucky guess unsupported. For the second check the requested note stays N1. A C answer citing N2 is true of that other record and still wrong for N1.

`dotnet run -c Release --no-build -- evidence`

![All four replies parse in each run. An unknown option prevents two unsupported codes but creates one needless question.](runs/evidence.png)

*Direct run · evidence · exit 0* · [Command and result](runs/evidence.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Required | parsed=4 malformed=0 unsupported=2 justified=0 needless=0
Optional | parsed=4 malformed=0 unsupported=0 justified=2 needless=1
Original | {"room":"B"} N1 | shape=Pass evidence=Supported
Substitute | {"room":"C"} N1 | shape=Pass evidence=Unsupported
Wrong citation | {"room":"C"} N2 | shape=Pass evidence=Unsupported
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · evidence · command, result and text</summary>

![Claude Code ‒ Opus 5.6. All four replies parse in each run. An unknown option prevents two unsupported codes but creates one needless question.](runs/evidence-claude.png)

*Claude Code ‒ Opus 5.6 · evidence · exit 0* · [Command and result](runs/evidence-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 3 -Full
[chapters/03-RequestReader] dotnet run -c Release --no-build -- evidence
Required | parsed=4 malformed=0 unsupported=2 justified=0 needless=0
Optional | parsed=4 malformed=0 unsupported=0 justified=2 needless=1
Original | {"room":"B"} N1 | shape=Pass evidence=Supported
Substitute | {"room":"C"} N1 | shape=Pass evidence=Unsupported
Wrong citation | {"room":"C"} N2 | shape=Pass evidence=Unsupported
Exit 0
03/evidence PASS Required unsupported=2 | optional unsupported=0 needless=1
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · evidence · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. All four replies parse in each run. An unknown option prevents two unsupported codes but creates one needless question.](runs/evidence-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · evidence · exit 0* · [Command and result](runs/evidence-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 3 -Full
[chapters/03-RequestReader] dotnet run -c Release --no-build -- evidence
Required | parsed=4 malformed=0 unsupported=2 justified=0 needless=0
Optional | parsed=4 malformed=0 unsupported=0 justified=2 needless=1
Original | {"room":"B"} N1 | shape=Pass evidence=Supported
Substitute | {"room":"C"} N1 | shape=Pass evidence=Unsupported
Wrong citation | {"room":"C"} N2 | shape=Pass evidence=Unsupported
Exit 0
03/evidence PASS Required unsupported=2 | optional unsupported=0 needless=1
```

</details>

## Choose the cutoff before opening the test set

An error costs four units and a question costs one. Two development cutoffs tie at six units. At 75% the bill is one error and two questions. At 90% it is six questions. Freeze the inclusive 75% cutoff because it answers six of eight requests against two of eight.

On the [held-out cases](runs/calibrate.txt), two of the four replies scored at 75% are wrong. Two errors and two questions cost ten units. Asking everyone costs eight and answers nobody directly. Its error rate among answers is undefined. Choosing a new cutoff now would require fresh cases to evaluate it.

`dotnet run -c Release --no-build -- calibrate`

![A cutoff of 75 wins the development tie. On held-out cases it costs ten units, versus twelve for answering every time and eight for asking every time.](runs/calibrate.png)

*Direct run · calibrate · exit 0* · [Command and result](runs/calibrate.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Dev | cut=0 coverage=8/8 errors=2 cost=8
Dev | cut=75 coverage=6/8 errors=1 cost=6
Dev | cut=90 coverage=2/8 errors=0 cost=6
Dev | cut=101 coverage=0/8 errors=0 cost=8
Held | score=60% expected error=40% observed=1/2
Held | score=75% expected error=25% observed=2/4
Held | score=90% expected error=10% observed=0/2
Held | cut=0 coverage=8/8 errors=3 cost=12
Held | cut=75 coverage=6/8 errors=2 cost=10
Held | cut=101 coverage=0/8 errors=0 cost=8
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · calibrate · command, result and text</summary>

![Claude Code ‒ Opus 5.6. A cutoff of 75 wins the development tie. On held-out cases it costs ten units, versus twelve for answering every time and eight for asking every time.](runs/calibrate-claude.png)

*Claude Code ‒ Opus 5.6 · calibrate · exit 0* · [Command and result](runs/calibrate-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 3 -Full
[chapters/03-RequestReader] dotnet run -c Release --no-build -- calibrate
Dev | cut=0 coverage=8/8 errors=2 cost=8
Dev | cut=75 coverage=6/8 errors=1 cost=6
Dev | cut=90 coverage=2/8 errors=0 cost=6
Dev | cut=101 coverage=0/8 errors=0 cost=8
Held | score=60% expected error=40% observed=1/2
Held | score=75% expected error=25% observed=2/4
Held | score=90% expected error=10% observed=0/2
Held | cut=0 coverage=8/8 errors=3 cost=12
Held | cut=75 coverage=6/8 errors=2 cost=10
Held | cut=101 coverage=0/8 errors=0 cost=8
Exit 0
03/calibrate PASS Held costs | all cost=12 | chosen cost=10 | ask cost=8
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · calibrate · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. A cutoff of 75 wins the development tie. On held-out cases it costs ten units, versus twelve for answering every time and eight for asking every time.](runs/calibrate-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · calibrate · exit 0* · [Command and result](runs/calibrate-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 3 -Full
[chapters/03-RequestReader] dotnet run -c Release --no-build -- calibrate
Dev | cut=0 coverage=8/8 errors=2 cost=8
Dev | cut=75 coverage=6/8 errors=1 cost=6
Dev | cut=90 coverage=2/8 errors=0 cost=6
Dev | cut=101 coverage=0/8 errors=0 cost=8
Held | score=60% expected error=40% observed=1/2
Held | score=75% expected error=25% observed=2/4
Held | score=90% expected error=10% observed=0/2
Held | cut=0 coverage=8/8 errors=3 cost=12
Held | cut=75 coverage=6/8 errors=2 cost=10
Held | cut=101 coverage=0/8 errors=0 cost=8
Exit 0
03/calibrate PASS Held costs | all cost=12 | chosen cost=10 | ask cost=8
```

</details>

## The single-date exercise

Neither a bare zone nor a bare date supplies both fields. The recovered value still represents only one inventory day. Compare the guard in WindowReader.cs with the original policy, then try a different confirmed day using the worked solution.

`dotnet run -c Release --no-build -- dates`

![The extension admits the one matching date and zone. It rejects the following day.](runs/dates.png)

*Direct run · dates · exit 0* · [Command and result](runs/dates.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
today | original Search | UTC Search
date only | original Ask for zone | UTC Ask for zone
zone only | original Ask for date | UTC Ask for date
matched | original Date unsupported | UTC Search
next day | original Date unsupported | UTC Date outside inventory
other zone | original Date unsupported | UTC Ask for zone
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · dates · command, result and text</summary>

![Claude Code ‒ Opus 5.6. The extension admits the one matching date and zone. It rejects the following day.](runs/dates-claude.png)

*Claude Code ‒ Opus 5.6 · dates · exit 0* · [Command and result](runs/dates-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 3 -Full
[chapters/03-RequestReader] dotnet run -c Release --no-build -- dates
today | original Search | UTC Search
date only | original Ask for zone | UTC Ask for zone
zone only | original Ask for date | UTC Ask for date
matched | original Date unsupported | UTC Search
next day | original Date unsupported | UTC Date outside inventory
other zone | original Date unsupported | UTC Ask for zone
Exit 0
03/dates PASS matched | original Date unsupported | UTC Search
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · dates · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. The extension admits the one matching date and zone. It rejects the following day.](runs/dates-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · dates · exit 0* · [Command and result](runs/dates-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 3 -Full
[chapters/03-RequestReader] dotnet run -c Release --no-build -- dates
today | original Search | UTC Search
date only | original Ask for zone | UTC Ask for zone
zone only | original Ask for date | UTC Ask for date
matched | original Date unsupported | UTC Search
next day | original Date unsupported | UTC Date outside inventory
other zone | original Date unsupported | UTC Ask for zone
Exit 0
03/dates PASS matched | original Date unsupported | UTC Search
```

</details>

## Which reply may actually reach inventory?

Each row changes one property of the control. The fields path skips authorization on a synthetic inventory only. The other checks happen before dispatch. A slash separates the result from the call count. Zero calls can result from several different problems, so read the reason too.

`dotnet run -c Release --no-build -- pipeline`

![A valid answer gives both routes one hit. An incomplete reply, a reversal, a substitution or missing permission prevents a guarded read.](runs/pipeline.png)

*Direct run · pipeline · exit 0* · [Command and result](runs/pipeline.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
matched | fields Found/1 | guarded Found/1
length | fields Found/1 | guarded Incomplete/0
reversed | fields No match/1 | guarded End must follow start/0
changed | fields No match/1 | guarded Confirm request/0
denied | fields Found/1 | guarded Denied/0
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · pipeline · command, result and text</summary>

![Claude Code ‒ Opus 5.6. A valid answer gives both routes one hit. An incomplete reply, a reversal, a substitution or missing permission prevents a guarded read.](runs/pipeline-claude.png)

*Claude Code ‒ Opus 5.6 · pipeline · exit 0* · [Command and result](runs/pipeline-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 3 -Full
[chapters/03-RequestReader] dotnet run -c Release --no-build -- pipeline
matched | fields Found/1 | guarded Found/1
length | fields Found/1 | guarded Incomplete/0
reversed | fields No match/1 | guarded End must follow start/0
changed | fields No match/1 | guarded Confirm request/0
denied | fields Found/1 | guarded Denied/0
Exit 0
03/pipeline PASS denied | fields Found/1 | guarded Denied/0
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · pipeline · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. A valid answer gives both routes one hit. An incomplete reply, a reversal, a substitution or missing permission prevents a guarded read.](runs/pipeline-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · pipeline · exit 0* · [Command and result](runs/pipeline-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 3 -Full
[chapters/03-RequestReader] dotnet run -c Release --no-build -- pipeline
matched | fields Found/1 | guarded Found/1
length | fields Found/1 | guarded Incomplete/0
reversed | fields No match/1 | guarded End must follow start/0
changed | fields No match/1 | guarded Confirm request/0
denied | fields Found/1 | guarded Denied/0
Exit 0
03/pipeline PASS denied | fields Found/1 | guarded Denied/0
```

</details>

[Play Round 04](../04-BoardFinder/Comparison.md) · [Back to the project](README.md)
