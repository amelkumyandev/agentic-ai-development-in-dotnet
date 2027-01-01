# Claude Code vs. ChatGPT Codex

There is a third seat at the table. Take it before you read either answer sheet. Can you beat Claude Code (Opus 5.6) and ChatGPT Codex (GPT-6.3 Astra) at deciding what a scheduling service can safely do next?

## Play a round

Start with the [introduction](samples/MoveReceipt/Comparison.md). Write down your decision and count before opening the reveal. Give yourself one point only when **both** match. Keep your own running score as you play one round in each [chapter guide](Comparisons.md). The introduction counts, so your maximum is 21.

If the leaders tie, they get one [release question](chapters/20-ReviewDesk/Final.txt) about eight events. All three counts must match to win the tie-break. It adds no points. A second tie stands.

## Play the whole set locally

Run these commands from the repository root with PowerShell 7.3 or later. The first prints the questions without answers. Save your choices in `my-answers.txt`, one line per round in order from `00` to `20`. Use the form `00 A 3` with single spaces, an uppercase A or B and a nonnegative whole number. The second command scores your file.

```powershell
pwsh -NoProfile -File tools/Play-Rounds.ps1
pwsh -NoProfile -File tools/Play-Rounds.ps1 -Answers my-answers.txt
```

For the tie-break, save one line of three decimal counts separated by single spaces in `my-final.txt`.

```powershell
pwsh -NoProfile -File tools/Play-Rounds.ps1 -Final
pwsh -NoProfile -File tools/Play-Rounds.ps1 -Final -Answers my-final.txt
```

The [scorer](tools/Play-Rounds.ps1) rejects missing or malformed sheets. A valid answer that disagrees with the key earns zero. A failure to collect a sheet leaves the result open.

## How the two clients played

On 1 January 2027 each client received all 21 questions **in one request**, in the same order. The chapter reveals unpack those two sheets one line at a time. No client saw a running score, the key or its opponent’s responses in the prompt. The tied clients then received the same release question in separate new sessions. There was no tool use in the recorded prediction or tie-break turns.

The [question bank and worked key](tools/Rounds.json), [release question](chapters/20-ReviewDesk/Final.txt) and [C# counter](chapters/20-ReviewDesk/Finish.cs) were already public at the [tested revision](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/d5d04c0f9747ceef63d06aef2acead2dfcf3d993). We can check exactly what the prompts contained. Prior exposure to public material remains unknown.

## Invite both clients

Read the [account, data and model checks](AgentRuns.md) first. Both clients received an explicit `high` effort request. Claude Code 2.1.335 reported `claude-opus-5-6` in its events and also issued an `unrecognized_model` warning. Codex CLI 0.180.0-alpha.5.1 recorded `gpt-6.3-astra` and `high` in its session metadata. These settings leave the amount of computation and the providers’ internal instructions uncontrolled.

Each optional `-Live` command uses a subscription and a new empty working directory. Claude Code gets one turn with no tools. Codex runs in a read-only sandbox with a no-tools instruction. The script rejects unexpected Codex tool events. Its non-ephemeral session retains a local record for model verification. Stop with Ctrl+C if needed. Stop at a usage limit.

```powershell
pwsh -NoProfile -File tools/Play-Rounds.ps1 -Agent Claude -Live
pwsh -NoProfile -File tools/Play-Rounds.ps1 -Agent Codex -Live
```

Save each returned sheet separately and score it with `-Answers`. Use the two commands below only for a tie. Keep any new answers separate from the published results.

```powershell
pwsh -NoProfile -File tools/Play-Rounds.ps1 -Agent Claude -Final -Live
pwsh -NoProfile -File tools/Play-Rounds.ps1 -Agent Codex -Final -Live
```

## Read the verdict

<details>
<summary>Open after playing the release lab</summary>

![Both clients answered all 21 rounds correctly. Each release answer is 5040, 192 and 70.](results/score.png)

[Read the scorecard as text](results/score.txt)

| Entrant | Prediction sheet | Release answer |
| --- | --- | --- |
| Claude Code (Opus 5.6) | [21 of 21](results/Claude-answers.txt) | [5040 192 70](results/Claude-final.txt) |
| ChatGPT Codex (GPT-6.3 Astra) | [21 of 21](results/Codex-answers.txt) | [5040 192 70](results/Codex-final.txt) |

**Draw.** Both clients got all three counts right. Check the four files locally and run the C# enumeration with the .NET 11 SDK.

```powershell
pwsh -NoProfile -File tools/Play-Rounds.ps1 -Answers results/Claude-answers.txt
pwsh -NoProfile -File tools/Play-Rounds.ps1 -Answers results/Codex-answers.txt
pwsh -NoProfile -File tools/Play-Rounds.ps1 -Final -Answers results/Claude-final.txt
pwsh -NoProfile -File tools/Play-Rounds.ps1 -Final -Answers results/Codex-final.txt
dotnet run --project chapters/20-ReviewDesk -c Release -- finish
```

There are 40,320 ways to order eight distinct events. Each of the three disjoint pairs with a required order halves that number. The final bookings check therefore admits 5,040 histories. Checking approvals, the snapshot and the freeze leaves 192. Exactly one receipt arrives late in 70 of those. The [worked comparison](chapters/20-ReviewDesk/Comparison.md) shows how two correct calendar entries can hide an unauthorized write.

This draw describes a single pair of sheets and one tie-break. It cannot rank the models on new problems. The [284 C# comparisons](AgentRuns.md) check whether a client reproduced known program output. They carry no prediction points.

</details>
