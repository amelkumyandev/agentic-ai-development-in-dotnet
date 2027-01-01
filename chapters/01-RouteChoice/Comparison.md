# What changed the suggestion?

Run `dotnet run -c Release -- compare`, then use `routes` and `study` for follow-up cases. Each mode starts with new in-memory data. The [paired cases](Comparison.cs) check both outcomes and count actual note reads independently.

## Facts and time

Treating an unresolved field as optional admits Cedar. Treating a photo as proof invents a digital requirement and admits Birch. Keeping the uncertainty asks the organizer in both cases. Optional really does admit Cedar when explicitly confirmed. Greater precision costs another form choice, but can prevent confidently sending a team to the wrong room.

With a start of 13:01 and a room closing at 13:00, circular subtraction wraps to 23 hours 59 minutes. Compare endpoints first. A different error occurs at the other boundary. A strict greater-than check rejects an exact half hour. [Schedule.cs](Schedule.cs) requires a positive intersection of at least the requested length. A single prevalidated appointment slot needs less machinery.

## Authority and effects

Both variants refuse the unauthorized request. Prefetch has already called the reader once. Delaying the read until the guard succeeds leaves the count at zero. With permission both paths read once. A permission check after a read cannot recall disclosed data. Prefetch is reasonable only for information the caller is already permitted to receive.

[The trace cases](Examples.cs) also compare a fixed workflow, a single scripted extraction and a per-turn chooser with the same confirmed reference. All three need one read and two host turns. The form starts with a stronger fact. The exercise isolates two further rules. Distance breaks the tie with Birch and ordinal ID breaks the remaining tie with Pine. See the [solution](Solution.md).

## The cost of another read

[Information.cs](Information.cs) compares asking now with reading first. The first useful note saves five assigned minutes against six minutes spent on reads. Two useful notes save ten minutes against those same six. The first win is four minutes across the batch. A saved image raises the probability of digital equipment to three in four, yet leaves one valid whiteboard history. The cost of an interruption matters only among actions the organizer permits.

## Claude Code vs. ChatGPT Codex · Round 01

Can you catch a needless peek at the meeting note before either contender shows you the read count?

**Play before looking.** Six requests cost five minutes each if we ask. Reading each note first costs one minute per request, then we ask only for unresolved requests. With one resolved, which costs less, asking (A) or reading (B)? How many resolutions first make reading strictly cheaper?

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code | ChatGPT Codex | Required answer |
| --- | --- | --- |
| A 2 | A 2 | A 2 |

Asking costs 30 minutes. Reading costs 31 with one resolution and 26 with two. The second resolution pays for the six reads.

Each contestant has 2 of 2 points. Award yourself one point only for both the decision and the number. [Play the rounds](../../Contest.md) or check the [recorded answers](../../results/score.png).

</details>

## Reproduce the C# comparison

From the repository root, prepare the [Release build and optional subscription sessions](../../AgentRuns.md). Chapter 1 selects this project. These previews show the instruction before you send it. Add `-Live` only to the last two commands for an actual service request.

```powershell
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 1 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 1 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 1 -Full
```

### What happened before the refusal?

Find the two refusals in the denied case and compare the note reader’s counters. Prefetch opens the note once, while the guard placed before the read leaves the counter at zero.

![The two command events agree on 3 cases. Find the two refusals in the denied case and compare the note reader’s counters. Prefetch opens the note once, while the guard placed before the read leaves the counter at zero.](runs/paired.png)

If the guarded count stays at zero even with access, compare the allowed row with the route that starts from a form. The form already supplies the board type. Its zero reads tell you nothing about whether a guard would have protected the note.

The chapter view above selects actual rows from the complete 30-case run. Open the two records below for each case. The viewer displays the clients’ tool events. Only the separate prediction round earns a point.

<details>
<summary>Claude Code · compare · command, result and text</summary>

![Claude Code compare result. Guarded reads stay at zero for a denied request. The time checks distinguish exact from disjoint windows.](runs/compare-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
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
<summary>ChatGPT Codex · compare · command, result and text</summary>

![ChatGPT Codex compare result. Guarded reads stay at zero for a denied request. The time checks distinguish exact from disjoint windows.](runs/compare-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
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
<summary>Claude Code · routes · command, result and text</summary>

![Claude Code routes result. The three routes from the same reference use two turns and one read.](runs/routes-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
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
<summary>ChatGPT Codex · routes · command, result and text</summary>

![ChatGPT Codex routes result. The three routes from the same reference use two turns and one read.](runs/routes-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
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
<summary>Claude Code · study · command, result and text</summary>

![Claude Code study result. Reading first saves four assigned minutes at two useful notes out of six.](runs/study-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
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
<summary>ChatGPT Codex · study · command, result and text</summary>

![ChatGPT Codex study result. Reading first saves four assigned minutes at two useful notes out of six.](runs/study-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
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

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build -- compare`

![Guarded reads stay at zero for a denied request. The time checks distinguish exact from disjoint windows.](runs/compare.png)

<details>
<summary>Read the output as text</summary>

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

`dotnet run -c Release --no-build -- routes`

![The three routes from the same reference use two turns and one read.](runs/routes.png)

<details>
<summary>Read the output as text</summary>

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

`dotnet run -c Release --no-build -- study`

![Reading first saves four assigned minutes at two useful notes out of six.](runs/study.png)

<details>
<summary>Read the output as text</summary>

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
