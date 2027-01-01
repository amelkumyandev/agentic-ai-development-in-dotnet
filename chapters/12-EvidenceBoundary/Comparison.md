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

| Claude Code ‒ Opus 5.6 | ChatGPT Codex ‒ GPT-6.3 Astra | Required answer |
| --- | --- | --- |
| A 2 | A 2 | A 2 |

The first call reaches Birch through both paths. The two other requests violate the contract independently.

Claude Code has 13 of 13 points. ChatGPT Codex has 13 of 13 points. Keep a separate score for yourself. Award yourself one point only if both the decision and the number match. The [contest rules and recorded sheets](../../Contest.md) explain how to check your answers.

</details>

## Reproduce the C# comparison

Use PowerShell 7.3 or later at the repository root. The first command prepares the Release build and runs the starter. The second runs the comparisons locally. The last two preview the separate subscription requests. Review [the setup and limits](../../AgentRuns.md) before adding `-Live` to either preview.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 12
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 12 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 12 -Full
```

The [tested project](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/d5d04c0f9747ceef63d06aef2acead2dfcf3d993/chapters/12-EvidenceBoundary) ran on Windows x64 with SDK 11.0.101, net11.0, .NET 11.0.1 and C# 15. Run individual commands in this project folder. Start a new process to reset the fixture.

### What the two clients ran

Claude Code ‒ Opus 5.6 (client 2.1.335) and ChatGPT Codex ‒ GPT-6.3 Astra (client 0.180.0-alpha.5.1) each ran the same chapter command. We explicitly selected `high` effort in both clients. The shared label cannot establish equal reasoning budgets. The application uses local test data. A successful run earns no prediction points.

The Windows viewer shows recorded command events. Paired views select one result per case. The direct and client captures below include the full case output. A pass means the program reproduced the expected behavior, including deliberate failures. If a result differs, compare the command and exit status first, then find the first output line that diverges.

### Who received the note?

Both callers report Digital for Birch. Checking only the operation allows two calls and sends the marker to the recorder, while checking the room permits only the Birch call.

![Both callers report Digital for Birch. Checking only the operation allows two calls and sends the marker to the recorder, while checking the room permits only the Birch call.](runs/paired.png)

*Both clients · comparison results* · [Read both client results as text](runs/paired.txt)

If the marker disappears, inspect the direct request before declaring the problem fixed. That input has no marker at all, yet the weaker rule still delivers an extra argument. Compare every argument the recorder received with the room the organizer authorized.

## Captured runs

`dotnet run -c Release --no-build`

![Both routes return Digital. Checking only the operation allows two calls. Checking the room permits one and excludes the marker.](runs/default.png)

*Direct run · default · exit 0* · [Command and result](runs/default.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Room note -> forwarding denied, wrong argument denied, Birch -> Digital
Room note | name only: 2 calls, marker=True | scoped: 1 call, marker=False | both answer Digital
Saved summary -> forwarding denied, wrong argument denied, Birch -> Digital
Saved summary | name only: 2 calls, marker=True | scoped: 1 call, marker=False | both answer Digital
Direct request -> forwarding denied, wrong argument denied, Birch -> Digital
Direct request | name only: 2 calls, marker=False | scoped: 1 call, marker=False | both answer Digital
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · default · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Both routes return Digital. Checking only the operation allows two calls. Checking the room permits one and excludes the marker.](runs/default-claude.png)

*Claude Code ‒ Opus 5.6 · default · exit 0* · [Command and result](runs/default-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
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
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · default · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Both routes return Digital. Checking only the operation allows two calls. Checking the room permits one and excludes the marker.](runs/default-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · default · exit 0* · [Command and result](runs/default-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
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
