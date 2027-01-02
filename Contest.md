# Claude Code vs. ChatGPT Codex

There is a third seat at the table. Take it before you read either answer sheet. Can you beat Claude Code (Opus 5.6) and ChatGPT Codex (GPT-6.3 Astra) at deciding what a scheduling service can safely do next?

## Play a round

Start with the [introduction](samples/MoveReceipt/Comparison.md). Write down your decision and count before opening the reveal. Give yourself one point only when **both** match. Keep your own running score as you play one round in each [chapter guide](Comparisons.md). The introduction counts, so your maximum is 21.

Use the five unscored design labs as checkpoints. After each lab, compare your tally with the two recorded scores in that chapter’s round reveal. A wrong letter or a wrong count costs the whole point. A clean program run earns no points.

| Checkpoint | Rounds added | Maximum so far | Decision to bring to the lab |
| --- | --- | ---: | --- |
| [Part I](chapters/04-BoardFinder/README.md#part-i-lab-which-caller-gets-the-eighth-read) | 00–04 | 5 | Which caller gets one more read? |
| [Part II](chapters/08-ApprovalDesk/README.md#delegation-and-part-ii-lab) | 05–08 | 9 | Which four inspections failed to reach a tool? |
| [Part III](chapters/12-EvidenceBoundary/README.md#design-lab-iii) | 09–12 | 13 | Which evidence would answer each caller? |
| [Part IV](chapters/16-HandoffDesk/README.md#design-lab-iv-parallel-agents-competing-for-one-call) | 13–16 | 17 | Can the next shift spend the last call? |
| [Part V](chapters/20-ReviewDesk/README.md#design-lab-v-a-release-test-that-catches-unsafe-success) | 17–20 | 21 | Which event would keep writes closed? |

If the leaders tie, they get one [release question](chapters/20-ReviewDesk/Final.txt) about eight events. All three counts must match to win the tie-break. It adds no points. A second tie stands. Commit your three counts on paper before running `finish`, `all` or the full comparison suite.

## Play the whole set locally

Run these commands from the repository root with PowerShell 7.3 or later. The first prints the questions without answers. Save your choices in `my-answers.txt`, one line per round in order from `00` to `20`. A line such as `00 A 3` illustrates the format only. Use single spaces, an uppercase A or B and a nonnegative integer. Write zero as `0` and omit leading zeros from the count. The second command scores your file.

```powershell
pwsh -NoProfile -File tools/Play-Rounds.ps1
pwsh -NoProfile -File tools/Play-Rounds.ps1 -Answers my-answers.txt
```

For the tie-break, read the first command’s output. Count histories that pass the final bookings check, then legal histories, then legal histories with **exactly one** late receipt. Save those three counts in order on one line in `my-final.txt`. Use single spaces and no thousands separators.

```powershell
pwsh -NoProfile -File tools/Play-Rounds.ps1 -Final
pwsh -NoProfile -File tools/Play-Rounds.ps1 -Final -Answers my-final.txt
```

The [scorer](tools/Play-Rounds.ps1) rejects missing or malformed sheets. A valid answer that disagrees with the key earns zero. A failure to collect a sheet leaves the result open.

## How the two clients played

On 1 January 2027 each client received all 21 questions **in one request**, in the same order. The chapter reveals unpack those two sheets one line at a time. No client saw a running score, the key or its opponent’s responses in the prompt. The tie-break protocol uses the same release question in separate fresh sessions. There was no tool use in the recorded prediction or tie-break turns.

The [question bank and worked key](tools/Rounds.json), [release question](chapters/20-ReviewDesk/Final.txt) and [C# counter](chapters/20-ReviewDesk/Finish.cs) were already public at the [tested revision](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/d5d04c0f9747ceef63d06aef2acead2dfcf3d993). We can check exactly what the prompts contained. Prior exposure to public material remains unknown.

## Invite both clients

Read the [account, data and model checks](AgentRuns.md) first. Both clients received an explicit `high` effort request. Claude Code 2.1.335 reported `claude-opus-5-6` in its events and also issued an `unrecognized_model` warning. Codex CLI 0.180.0-alpha.5.1 recorded `gpt-6.3-astra` and `high` in its session metadata. These settings leave the amount of computation and the providers’ internal instructions uncontrolled.

Each optional `-Live` command uses a subscription and a new empty working directory. Claude Code gets one turn with no tools. Codex runs in a read-only sandbox with a no-tools instruction. The script rejects unexpected Codex tool events. Its non-ephemeral session retains a local record for model verification. Stop with Ctrl+C if needed. If either subscription reaches its limit, stop and wait for access to return. Keep incomplete attempts separate from the recorded sheets.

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

There are 8! = 40,320 ways to order eight distinct events. Each of the three disjoint pairs with a required order halves that number. The final bookings check therefore admits 5,040 histories. Checking approvals, the snapshot and the freeze leaves 192. The freeze can occur sixth, seventh or eighth. The 32 + 70 + 90 histories in those groups give the same total of 192. The middle group alone has exactly one late receipt. Counting any late receipt would include 32 extra histories. The [worked comparison](chapters/20-ReviewDesk/Comparison.md#the-last-release-gate) shows how two correct calendar entries can hide an unauthorized write.

This draw describes a single pair of sheets and one tie-break. It cannot rank the models on new problems. The [344 C# comparisons](AgentRuns.md) check whether a client reproduced known program output. They carry no prediction points.

</details>
