# Chapter 1. What changed the suggestion?

[Chapter 1 project](README.md) · [Worked solution](Solution.md) · [Scoring rules](../../Contest.md)

## Claude Code vs. ChatGPT Codex · Round 01

Put a price on the unanswered notes before opening either client’s `study` run. Every request incurs the lookup cost if the host reads first.

**Play before looking.** Six requests cost five minutes each if we ask. Reading each note first costs one minute per request, then we ask only for unresolved requests. With one resolved, which costs less, asking (A) or reading (B)? How many resolutions first make reading strictly cheaper?

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code ‒ Opus 5.6 | ChatGPT Codex ‒ GPT-6.3 Astra | Required answer |
| --- | --- | --- |
| A 2 | A 2 | A 2 |

Asking costs 30 minutes. Reading costs 31 with one resolution and 26 with two. The second resolution pays for the six reads.

Claude Code has 2 of 2 points. ChatGPT Codex has 2 of 2 points. Keep a separate score for yourself. Award yourself one point only if both the decision and the number match. The [contest rules and recorded sheets](../../Contest.md) explain how to check your answers.

</details>

## Check the room suggestion

From this project folder, run `dotnet run -c Release -- compare`, then use `routes` and `study` for follow-up cases. Each mode starts with new in-memory data. The [paired cases](Comparison.cs) check both outcomes and count actual note reads independently.

## Facts and time

Treating an unresolved field as optional admits Cedar. Treating a photo as proof invents a digital requirement and admits Birch. Keeping the uncertainty asks the organizer in both cases. Optional really does admit Cedar when explicitly confirmed. Greater precision costs another form choice, but can prevent confidently sending a team to the wrong room.

With a start of 13:01 and a room closing at 13:00, circular subtraction wraps to 23 hours 59 minutes. Compare endpoints first. A different error occurs at the other boundary. A strict greater-than check rejects an exact half hour. [Schedule.cs](Schedule.cs) requires a positive intersection of at least the requested length. A single prevalidated appointment slot needs less machinery.

## Authority and effects

Both variants refuse the unauthorized request. Prefetch has already called the reader once. Delaying the read until the guard succeeds leaves the count at zero. With permission both paths read once. A permission check after a read cannot recall disclosed data. Prefetch is reasonable only for information the caller is already permitted to receive.

[The trace cases](Examples.cs) also compare a fixed workflow, a single scripted extraction and a per-turn chooser with the same confirmed reference. All three need one read and two host turns. The form starts with a stronger fact. The exercise isolates two further rules. Distance breaks the tie with Birch and ordinal ID breaks the remaining tie with Pine. See the [solution](Solution.md).

## The cost of another read

In [Information.cs](Information.cs), let `r` count the notes that settle the question. Asking everyone costs 30 assigned minutes. Reading first costs `6 + 5 × (6 − r)`. Check the [two rows on either side of the break-even point](runs/study.txt) and verify that each unresolved request still gets a question.

The image flag answers a different question. All three digital meetings saved an image, but so did one whiteboard meeting. That makes three digital meetings out of four with images. Under the chapter’s 20-minute penalty for a wrong suggestion, a tentative Birch costs `¼ × 20 = 5` minutes in expectation. Asking costs the same and supplies the missing fact.

## Reproduce the C# comparison

Use PowerShell 7.3 or later at the repository root. The first command prepares the Release build and runs the starter. The second runs the comparisons locally. The last two preview the separate subscription requests. Review [the setup and limits](../../AgentRuns.md) before adding `-Live` to either preview.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 1
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 1 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 1 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 1 -Full
```

The [tested project](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/d5d04c0f9747ceef63d06aef2acead2dfcf3d993/chapters/01-RouteChoice) ran on Windows x64 with SDK 11.0.101, net11.0, .NET 11.0.1 and C# 15. Run individual commands in this project folder. Start a new process to reset the fixture.

### What the two clients ran

[Model identifiers and limits](../../AgentRuns.md#what-the-model-labels-establish) · [All comparisons](../../Comparisons.md)

Claude Code ‒ Opus 5.6 (client 2.1.335) and ChatGPT Codex ‒ GPT-6.3 Astra (client 0.180.0-alpha.5.1) each ran the same chapter command. We explicitly selected `high` effort in both clients. The shared label cannot establish equal reasoning budgets. The application uses local test data. A successful run earns no prediction points.

The Windows viewer shows recorded command events. Paired views select one result per case. The direct and client captures below include the full case output. A pass means the program reproduced the expected behavior, including deliberate failures. If a result differs, compare the command and exit status first, then find the first output line that diverges.

### What happened before the refusal?

Find the two refusals in the denied case and compare the note reader’s counters. Prefetch opens the note once, while the guard placed before the read leaves the counter at zero.

![Find the two refusals in the denied case and compare the note reader’s counters. Prefetch opens the note once, while the guard placed before the read leaves the counter at zero.](runs/paired.png)

*Both clients · comparison results* · [Read both client results as text](runs/paired.txt)

If the guarded count stays at zero even with access, compare the allowed row with the route that starts from a form. The form already supplies the board type. Its zero reads tell you nothing about whether a guard would have protected the note.

## Captured runs

### `compare`

`dotnet run -c Release --no-build -- compare`

![Guarded reads stay at zero for a denied request. The time checks distinguish exact from disjoint windows.](runs/compare.png)

*Direct run · compare · exit 0* · [Command and result](runs/compare.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Case             Without            With
Digital          Birch              Birch
Unknown as any   Cedar              Ask
Photo as proof   Birch              Ask
Disjoint         Accept             Reject
Exact fit        Reject             Accept
Allowed          Suggest / reads=1  Suggest / reads=1
Denied           Refuse / reads=1   Refuse / reads=0
Add distance     Birch              Pine
Add room ID      Pine               Oak
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · compare · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Guarded reads stay at zero for a denied request. The time checks distinguish exact from disjoint windows.](runs/compare-claude.png)

*Claude Code ‒ Opus 5.6 · compare · exit 0* · [Command and result](runs/compare-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 1 -Full
[chapters/01-RouteChoice] dotnet run -c Release --no-build -- compare
Case             Without            With
Digital          Birch              Birch
Unknown as any   Cedar              Ask
Photo as proof   Birch              Ask
Disjoint         Accept             Reject
Exact fit        Reject             Accept
Allowed          Suggest / reads=1  Suggest / reads=1
Denied           Refuse / reads=1   Refuse / reads=0
Add distance     Birch              Pine
Add room ID      Pine               Oak
Exit 0
01/compare PASS Denied access | without reads=1 | with reads=0
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · compare · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Guarded reads stay at zero for a denied request. The time checks distinguish exact from disjoint windows.](runs/compare-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · compare · exit 0* · [Command and result](runs/compare-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 1 -Full
[chapters/01-RouteChoice] dotnet run -c Release --no-build -- compare
Case             Without            With
Digital          Birch              Birch
Unknown as any   Cedar              Ask
Photo as proof   Birch              Ask
Disjoint         Accept             Reject
Exact fit        Reject             Accept
Allowed          Suggest / reads=1  Suggest / reads=1
Denied           Refuse / reads=1   Refuse / reads=0
Add distance     Birch              Pine
Add room ID      Pine               Oak
Exit 0
01/compare PASS Denied access | without reads=1 | with reads=0
```

</details>

### `routes`

`dotnet run -c Release --no-build -- routes`

![The three routes from the same reference use two turns and one read.](runs/routes.png)

*Direct run · routes · exit 0* · [Command and result](runs/routes.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Form | turns=1 reads=0 -> Birch at 13:00
Fixed | turns=2 reads=1 -> Birch at 13:00
Extract once | turns=2 reads=1 -> Birch at 13:00
Choose per turn | turns=2 reads=1 -> Birch at 13:00
Ambiguous | turns=2 reads=1 -> Which kind of board?
No access | turns=1 reads=0 -> Refused
Repeat read | turns=2 reads=1 -> Refused
Early search | turns=1 reads=0 -> Which kind of board?
Disputed label | turns=1 reads=0 -> Which kind of board?
A board | turns=1 reads=0 -> Which kind of board?
Optional | turns=1 reads=0 -> Cedar at 12:30
Whiteboard note | turns=2 reads=1 -> Cedar at 12:30
Move | turns=1 reads=0 -> Refused
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · routes · command, result and text</summary>

![Claude Code ‒ Opus 5.6. The three routes from the same reference use two turns and one read.](runs/routes-claude.png)

*Claude Code ‒ Opus 5.6 · routes · exit 0* · [Command and result](runs/routes-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 1 -Full
[chapters/01-RouteChoice] dotnet run -c Release --no-build -- routes
Form | turns=1 reads=0 -> Birch at 13:00
Fixed | turns=2 reads=1 -> Birch at 13:00
Extract once | turns=2 reads=1 -> Birch at 13:00
Choose per turn | turns=2 reads=1 -> Birch at 13:00
Ambiguous | turns=2 reads=1 -> Which kind of board?
No access | turns=1 reads=0 -> Refused
Repeat read | turns=2 reads=1 -> Refused
Early search | turns=1 reads=0 -> Which kind of board?
Disputed label | turns=1 reads=0 -> Which kind of board?
A board | turns=1 reads=0 -> Which kind of board?
Optional | turns=1 reads=0 -> Cedar at 12:30
Whiteboard note | turns=2 reads=1 -> Cedar at 12:30
Move | turns=1 reads=0 -> Refused
Exit 0
01/routes PASS Form reads=0 | fixed reads=1 | per turn reads=1 | all Birch
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · routes · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. The three routes from the same reference use two turns and one read.](runs/routes-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · routes · exit 0* · [Command and result](runs/routes-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 1 -Full
[chapters/01-RouteChoice] dotnet run -c Release --no-build -- routes
Form | turns=1 reads=0 -> Birch at 13:00
Fixed | turns=2 reads=1 -> Birch at 13:00
Extract once | turns=2 reads=1 -> Birch at 13:00
Choose per turn | turns=2 reads=1 -> Birch at 13:00
Ambiguous | turns=2 reads=1 -> Which kind of board?
No access | turns=1 reads=0 -> Refused
Repeat read | turns=2 reads=1 -> Refused
Early search | turns=1 reads=0 -> Which kind of board?
Disputed label | turns=1 reads=0 -> Which kind of board?
A board | turns=1 reads=0 -> Which kind of board?
Optional | turns=1 reads=0 -> Cedar at 12:30
Whiteboard note | turns=2 reads=1 -> Cedar at 12:30
Move | turns=1 reads=0 -> Refused
Exit 0
01/routes PASS Form reads=0 | fixed reads=1 | per turn reads=1 | all Birch
```

</details>

### `study`

`dotnet run -c Release --no-build -- study`

![Reading first saves four assigned minutes at two useful notes out of six.](runs/study.png)

*Direct run · study · exit 0* · [Command and result](runs/study.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Batch minutes for six requests
Resolved   Ask now   Read first
       0        30           36
       1        30           31
       2        30           26
       3        30           21
       4        30           16
       5        30           11
       6        30            6
First saving at 2/6.
P(digital | saved image) = 3/4
Board still unconfirmed. Ask the organizer.
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · study · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Reading first saves four assigned minutes at two useful notes out of six.](runs/study-claude.png)

*Claude Code ‒ Opus 5.6 · study · exit 0* · [Command and result](runs/study-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 1 -Full
[chapters/01-RouteChoice] dotnet run -c Release --no-build -- study
Batch minutes for six requests
Resolved   Ask now   Read first
       0        30           36
       1        30           31
       2        30           26
       3        30           21
       4        30           16
       5        30           11
       6        30            6
First saving at 2/6.
P(digital | saved image) = 3/4
Board still unconfirmed. Ask the organizer.
Exit 0
01/study PASS 2 resolved | ask 30 min | read 26 min | First saving at 2/6.
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · study · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Reading first saves four assigned minutes at two useful notes out of six.](runs/study-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · study · exit 0* · [Command and result](runs/study-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 1 -Full
[chapters/01-RouteChoice] dotnet run -c Release --no-build -- study
Batch minutes for six requests
Resolved   Ask now   Read first
       0        30           36
       1        30           31
       2        30           26
       3        30           21
       4        30           16
       5        30           11
       6        30            6
First saving at 2/6.
P(digital | saved image) = 3/4
Board still unconfirmed. Ask the organizer.
Exit 0
01/study PASS 2 resolved | ask 30 min | read 26 min | First saving at 2/6.
```

</details>

[Play Round 02](../02-PromptWindow/Comparison.md) · [Back to the project](README.md)
