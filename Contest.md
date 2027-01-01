# Claude Code vs. ChatGPT Codex

There is a third seat at the table. Take it before you read either answer sheet.

## Play a round

Start with the introduction, then play one round in each [chapter guide](Comparisons.md). Each question calls for a letter and a number. Give yourself one point only if both match. The introductory question counts, so the most you can earn before the release lab is 21. If the leaders are tied, use the [final question](chapters/20-ReviewDesk/Final.txt). All three counts must match. One tie-break only. A second tie stands.

To play on paper, print the questions with the first command. Write one answer per line in the form `00 A 3`, with the two-digit round number, a letter and a nonnegative integer. Save all 21 lines in a text file. The second command scores your file locally.

```powershell
pwsh -NoProfile -File tools/Play-Rounds.ps1
pwsh -NoProfile -File tools/Play-Rounds.ps1 -Answers my-answers.txt
pwsh -NoProfile -File tools/Play-Rounds.ps1 -Final
pwsh -NoProfile -File tools/Play-Rounds.ps1 -Final -Answers my-final.txt
```

## Invite the two coding tools

Review the [account and data conditions](AgentRuns.md) first. These optional commands use your subscriptions. Each invocation sends the displayed questions to one service in a clean temporary working directory. The script omits the answer key. It offers Claude Code no tools and requests a read-only Codex session with no tools used. It rejects unexpected tool activity in the checked Codex events. Stop with Ctrl+C if needed. Keep any new results separate from the recorded sheets.

```powershell
pwsh -NoProfile -File tools/Play-Rounds.ps1 -Agent Claude -Live
pwsh -NoProfile -File tools/Play-Rounds.ps1 -Agent Codex -Live
pwsh -NoProfile -File tools/Play-Rounds.ps1 -Agent Claude -Final -Live
pwsh -NoProfile -File tools/Play-Rounds.ps1 -Agent Codex -Final -Live
```

The [question bank and worked key](tools/Rounds.json) were fixed at revision `c603cfb7f7fda3dfa6f4ed2766a983095b4a7f59` before the first batch. Each tool received all 21 questions together in the same order. The chapter-by-chapter reveal follows that order. No answers from the other tool entered the prompt. The [release question](chapters/20-ReviewDesk/Final.txt) and [C# counter](chapters/20-ReviewDesk/Finish.cs) were fixed separately at `5e696f659f2e10295705d244528ea6d9822b4d99` after the tie and before either tool attempted the final.

## Read the verdict

<details>
<summary>Open after playing the release lab</summary>

![Both answer sheets agree on all 21 rounds. Each final answer is 5040, 192 and 70.](results/score.png)

| Entrant | Prediction sheet | Release answer |
| --- | --- | --- |
| Claude Code | [21 of 21](results/Claude-answers.txt) | [5040 192 70](results/Claude-final.txt) |
| ChatGPT Codex | [21 of 21](results/Codex-answers.txt) | [5040 192 70](results/Codex-final.txt) |

**Draw.** In the first attempt at the final, the launcher reused the name of a PowerShell switch for a collection of Codex messages. The collector stopped before recording that response. We discarded the incomplete pair, renamed the collection and repeated the same prompt once with both tools. Neither received the key or the earlier responses.

Run the local deciding check with `dotnet run --project chapters/20-ReviewDesk -c Release -- finish`. Two correct calendar entries would admit 5,040 histories. Only 192 respect the ordering rules. Exactly one receipt arrives late in 70 of those. The [worked comparison](chapters/20-ReviewDesk/Comparison.md) explains how a final-state check can accept an unauthorized write.

Every number here belongs to one recorded set of synthetic questions from 1 January 2027. Different client instructions, model versions and sampling can change a later answer. The commands in the [reproduction experiment](AgentRuns.md) test a separate skill. Launching C# successfully cannot earn a prediction point.

</details>
