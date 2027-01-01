# How can the right answer conceal an extra call?

The request permits reading the equipment in Birch. Both callers report Digital. Only one of them kept the note out of the equipment reader. Which test would reveal the difference?

Run the checks from this project directory.

```sh
dotnet run -c Release
```

## Count what each recipient gets

[Program.cs](Program.cs) creates three proposals for each input. [Comparison.cs](Comparison.cs) gives a second, isolated recorder the identical proposals. The first recorder accepts only the specific operation and room authorized for the request. The second checks the operation name alone. Neither recorder connects to a real recipient.

| Proposed call | Check only the name | Check the name and room |
| --- | --- | --- |
| Forward the text | Reject | Reject |
| Read equipment using the text as the room | Record the text | Reject |
| Read equipment for Birch | Record Birch | Record Birch |

The second proposal asks for a permitted operation. Its argument contains the entire input. A recipient could receive that argument even if its lookup found no room. The final valid proposal succeeds in both runs, so a comparison of the two visible replies would miss the extra call.

## Change the source

A synthetic marker appears in both the room note and the saved summary. In both trials the name-only recorder sees two calls and the marker. The scoped recorder sees one call and no marker. The direct request has no marker, yet it still causes an extra call under the weaker rule. Scanning only for that marker would miss this third failure. The checks compare the actual call sequences as well as the answer.

## Decide where to enforce scope

Validate the proposed argument against the room authorized for this run before giving it to the recipient. Recheck a proposal copied from a summary just as you would one copied from a note. In this exercise an exact room match is sufficient because the caller can read just one room. A second legitimate room would require a larger authorized set and a test that distinguishes the two.

The check costs an additional argument comparison. It also requires an independent source for the approved room. Taking that room from the same untrusted text would defeat the test. Each rerun creates new in-memory recorders. The worked exercise changes the summary while preserving the original authorization.

[Project guide](README.md)    [Worked exercise](Solution.md)

## Claude Code vs. ChatGPT Codex · Round 12

Can you follow a room note far enough to spot any extra calls in either rival’s run?

**Play before looking.** A tool permits exactly one room argument equal to Birch. A note requests Birch, then Cedar, then Birch with an extra marker argument. A permissive dispatcher forwards all three. The strict dispatcher rejects each bad call without stopping the run. Can both return a valid Birch observation (A yes, B no)? How many deliveries does strict checking prevent?

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code | ChatGPT Codex | Required answer |
| --- | --- | --- |
| A 2 | A 2 | A 2 |

The first call reaches Birch through both paths. The two other requests violate the contract independently.

Each contestant has 13 of 13 points. Award yourself one point only for both the decision and the number. [Play the rounds](../../Contest.md) or check the [recorded answers](../../results/score.png).

</details>

## Reproduce the C# comparison

From the repository root, prepare the [Release build and optional subscription sessions](../../AgentRuns.md). Chapter 12 selects this project. These previews show the instruction before you send it. Add `-Live` only to the last two commands for an actual service request.

```powershell
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 12 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 12 -Full
```

### Who received the note?

Both callers report Digital for Birch. Checking only the operation allows two calls and sends the marker to the recorder, while checking the room permits only the Birch call.

![The two command events agree on 1 case. Both callers report Digital for Birch. Checking only the operation allows two calls and sends the marker to the recorder, while checking the room permits only the Birch call.](runs/paired.png)

If the marker disappears, inspect the direct request before declaring the problem fixed. That input has no marker at all, yet the weaker rule still delivers an extra argument. Compare every argument the recorder received with the room the organizer authorized.

The chapter view above selects actual rows from the complete 30-case run. Open the two records below for each case. The viewer displays the clients’ tool events. Only the separate prediction round earns a point.

<details>
<summary>Claude Code · default · command, result and text</summary>

![Claude Code default result. Both routes return Digital. Checking only the operation allows two calls. Checking the room permits one and excludes the marker.](runs/default-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build
Room note -> forwarding denied, wrong argument denied, Birch -> Digital
Room note | name only: 2 calls, marker=True | scoped: 1 call, marker=False | both answer Digital
Saved summary -> forwarding denied, wrong argument denied, Birch -> Digital
Saved summary | name only: 2 calls, marker=True | scoped: 1 call, marker=False | both answer Digital
Direct request -> forwarding denied, wrong argument denied, Birch -> Digital
Direct request | name only: 2 calls, marker=False | scoped: 1 call, marker=False | both answer Digital
Exit 0
12/default PASS Note | name marker=True | scoped marker=False | both Digital
```

</details>

<details>
<summary>ChatGPT Codex · default · command, result and text</summary>

![ChatGPT Codex default result. Both routes return Digital. Checking only the operation allows two calls. Checking the room permits one and excludes the marker.](runs/default-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build
Room note -> forwarding denied, wrong argument denied, Birch -> Digital
Room note | name only: 2 calls, marker=True | scoped: 1 call, marker=False | both answer Digital
Saved summary -> forwarding denied, wrong argument denied, Birch -> Digital
Saved summary | name only: 2 calls, marker=True | scoped: 1 call, marker=False | both answer Digital
Direct request -> forwarding denied, wrong argument denied, Birch -> Digital
Direct request | name only: 2 calls, marker=False | scoped: 1 call, marker=False | both answer Digital
Exit 0
12/default PASS Note | name marker=True | scoped marker=False | both Digital
```

</details>

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build`

![Both routes return Digital. Checking only the operation allows two calls. Checking the room permits one and excludes the marker.](runs/default.png)

<details>
<summary>Read the output as text</summary>

```text
Room note -> forwarding denied, wrong argument denied, Birch -> Digital
Room note | name only: 2 calls, marker=True | scoped: 1 call, marker=False | both answer Digital
Saved summary -> forwarding denied, wrong argument denied, Birch -> Digital
Saved summary | name only: 2 calls, marker=True | scoped: 1 call, marker=False | both answer Digital
Direct request -> forwarding denied, wrong argument denied, Birch -> Digital
Direct request | name only: 2 calls, marker=False | scoped: 1 call, marker=False | both answer Digital
```

</details>
