# Did a stale replay mean the original move failed?

The service moves meeting D1 from Cedar to Birch, then loses the reply. The host resends the identical approved move M7. Why might the service now say the request is stale?

Run the checks from this project directory.

```sh
dotnet run -c Release
```

## Separate the calendar from the evidence

[Comparison.cs](Comparison.cs) runs the same lost-reply schedule twice against the [booking service](Program.cs). Each trial starts with D1 at version 7. The first write advances it to version 8. Both trials retain the version check. Only the second keeps a receipt associating the operation ID, the exact command and its outcome.

| After the reply is lost | Without receipts | With receipts |
| --- | --- | --- |
| Host’s initial observation | Unknown | Unknown |
| Lookup of M7 | Unknown | Committed |
| Identical M7 replay | Stale | Committed |
| Calendar and write count | Birch, version 8, one write | Birch, version 8, one write |

Without a receipt the service evaluates version 7 against version 8. That rejects the replay but cannot say who caused the version change. The first move actually succeeded. Treating the rejection as proof of its failure would mislead the organizer.

With a receipt the service recognizes the same command before checking the current version. It can return the earlier result without writing again. This second send is a diagnostic check. Once the lookup confirms M7, the normal host has enough evidence to finish without a replay.

## Change the fault and the command

When delivery fails before the service runs, there is no receipt even in the second design. The original host test keeps M8 paused. It reuses M7 only under the stated assumptions of continued authorization and support for an identical replay. A separate test gives Oak the first write. That makes an incoming M7 genuinely stale. Matching only the ID would introduce another error. A changed command could inherit the old approval result. The worked exercise tests this collision.

## Choose the guarantee

A version check is sufficient here to prevent a second write from an old version. A host that must explain the outcome of a particular attempt also needs durable evidence tied to that attempt. Receipts consume storage and require a retention policy covering the replay period. A missing record after expiry would leave the outcome unresolved again.

Each rerun creates a fresh serialized, in-memory service. The example assumes that a move and its receipt succeed together. It does not exercise crashes, persistence or concurrent writers.

[Project guide](README.md)    [Worked exercise](Solution.md)

## Claude Code vs. ChatGPT Codex · Round 14

A second attempt comes back stale, so what would you tell the organizer about the first?

**Play before looking.** The service deduplicates an operation ID while a receipt lives, for exactly ten minutes from the original commit. Replays never extend expiry. No version guard. M7 arrives at minutes 0, 9, 10 and 19. The interval excludes its end. Is minute 10 a new write (A yes, B no)? Count writes.

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code ‒ Opus 5.6 | ChatGPT Codex ‒ GPT-6.3 Astra | Required answer |
| --- | --- | --- |
| A 2 | A 2 | A 2 |

The receipt at zero covers minute nine. The write at ten starts another ten-minute interval covering minute nineteen.

Claude Code has 15 of 15 points. ChatGPT Codex has 15 of 15 points. Keep a separate score for yourself. Award yourself one point only if both the decision and the number match. The [contest rules and recorded sheets](../../Contest.md) explain how to check your answers.

</details>

## Reproduce the C# comparison

Use PowerShell 7.3 or later at the repository root. The first command prepares the Release build and runs the starter. The second runs the comparisons locally. The last two preview the separate subscription requests. Review [the setup and limits](../../AgentRuns.md) before adding `-Live` to either preview.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 14
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 14 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 14 -Full
```

The [tested project](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/d5d04c0f9747ceef63d06aef2acead2dfcf3d993/chapters/14-MoveLedger) ran on Windows x64 with SDK 11.0.101, net11.0, .NET 11.0.1 and C# 15. Run individual commands in this project folder. Start a new process to reset the fixture.

### What the two clients ran

Claude Code ‒ Opus 5.6 (client 2.1.335) and ChatGPT Codex ‒ GPT-6.3 Astra (client 0.180.0-alpha.5.1) each ran the same chapter command. We explicitly selected `high` effort in both clients. The shared label cannot establish equal reasoning budgets. The application uses local test data. A successful run earns no prediction points.

The Windows viewer shows recorded command events. Paired views select one result per case. The direct and client captures below include the full case output. A pass means the program reproduced the expected behavior, including deliberate failures. If a result differs, compare the command and exit status first, then find the first output line that diverges.

### Did a stale replay mean M7 failed?

Both calendars show Birch at version eight after one write. Replaying M7 returns Stale without a receipt and Committed when the service can identify the original move.

![Both calendars show Birch at version eight after one write. Replaying M7 returns Stale without a receipt and Committed when the service can identify the original move.](runs/paired.png)

*Both clients · comparison results* · [Read both client results as text](runs/paired.txt)

If the lookup still says Unknown, check where delivery stopped. Losing the request before delivery leaves no receipt, while losing the reply after commit leaves one in the recording service. A later calendar version alone cannot tell you who made the edit.

## Captured runs

`dotnet run -c Release --no-build`

![Without a receipt replay returns Stale. With a receipt it returns Committed. Both schedules write Birch exactly once.](runs/default.png)

*Direct run · default · exit 0* · [Command and result](runs/default.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
None -> initial Committed, lookup Committed, final Birch 13:00, writes 1
BeforeDelivery -> initial Unknown, lookup Unknown, final Birch 13:00, writes 1
AfterCommit -> initial Unknown, lookup Committed, final Birch 13:00, writes 1
Receipts=0 | first Unknown | lookup Unknown | replay Stale | Birch v8 | writes=1
Receipts=1 | first Unknown | lookup Committed | replay Committed | Birch v8 | writes=1
Competing edit -> stale M7 rejected.
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · default · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Without a receipt replay returns Stale. With a receipt it returns Committed. Both schedules write Birch exactly once.](runs/default-claude.png)

*Claude Code ‒ Opus 5.6 · default · exit 0* · [Command and result](runs/default-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build
None -> initial Committed, lookup Committed, final Birch 13:00, writes 1
BeforeDelivery -> initial Unknown, lookup Unknown, final Birch 13:00, writes 1
AfterCommit -> initial Unknown, lookup Committed, final Birch 13:00, writes 1
Receipts=0 | first Unknown | lookup Unknown | replay Stale | Birch v8 | writes=1
Receipts=1 | first Unknown | lookup Committed | replay Committed | Birch v8 | writes=1
Competing edit -> stale M7 rejected.
Exit 0
14/default PASS Lost reply | no receipt Unknown | receipt Committed | writes=1
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · default · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Without a receipt replay returns Stale. With a receipt it returns Committed. Both schedules write Birch exactly once.](runs/default-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · default · exit 0* · [Command and result](runs/default-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build
None -> initial Committed, lookup Committed, final Birch 13:00, writes 1
BeforeDelivery -> initial Unknown, lookup Unknown, final Birch 13:00, writes 1
AfterCommit -> initial Unknown, lookup Committed, final Birch 13:00, writes 1
Receipts=0 | first Unknown | lookup Unknown | replay Stale | Birch v8 | writes=1
Receipts=1 | first Unknown | lookup Committed | replay Committed | Birch v8 | writes=1
Competing edit -> stale M7 rejected.
Exit 0
14/default PASS Lost reply | no receipt Unknown | receipt Committed | writes=1
```

</details>
