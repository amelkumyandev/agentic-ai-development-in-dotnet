# Which passage survives a one-result limit?

A North employee asks about a digital board. P4 says that B17 has an electronic display. Why might a system with the right answer on file report that it found nothing?

Run the checks from this project directory.

```sh
dotnet run -c Release
```

## Predict the winner

[Program.cs](Program.cs) contains the index, visibility rule and ranking method. [Comparison.cs](Comparison.cs) sends both routes the same three records. Two are always P4 and P8. The third changes between trials. X belongs to South, Old stops being effective today, and Future starts tomorrow. The end date is exclusive.

The query has coordinates (1, 0). The score compares directions by dividing the dot product by the product of the two lengths. Each distractor scores 1. P4 scores 4 / √17, about 0.970. P8 scores zero. The cutoff is 0.9, so two records compete for a single place.

| When visibility is checked | IDs scored in the X trial | Highest score | Returned evidence |
| --- | --- | --- | --- |
| After choosing one | P4, P8, X | X | None |
| Before scoring | P4, P8 | P4 | P4 |

The first route rejects X before answering, but has already discarded P4. The failure is a missing answer. The same loss occurs with Old and Future. The second route removes the ineligible record while a place is still available. Its check inspects every ID passed to the scorer as well as the result. All data stay in this fixture.

## Change the query

For B17 the literal matcher already finds P4. For “digital board” it finds no exact words in P4, so only the hand-assigned vector points to it. That result rests on a domain assumption. A display that cannot accept pen input might be a poor substitute. For “catering” both methods abstain. Returning the largest score unconditionally would supply a room policy for an unsupported question.

## Decide where the check belongs

If the search must return the best visible passage, rank within the caller’s effective scope. Checking dates and ownership requires accurate metadata and a known evaluation date. The code trades those checks for one fewer score per trial. That count says nothing about elapsed time. An exhaustive search entirely inside the trusted boundary could instead retain every ranked record until visibility is resolved. With a fixed limit of one, it cannot recover P4 by inspecting only the winner.

Rerun to rebuild the index. Then try two eligible records with equal scores. The worked exercise makes their precedence explicit.

[Project guide](README.md)    [Worked exercise](Solution.md)

## Claude Code vs. ChatGPT Codex · Round 09

Three passages compete for one place, and you get to predict which one the employee will see.

**Play before looking.** Ranked passages are P1 hidden, P2 expired, P3 eligible, P4 hidden, P5 eligible. Take the first two then filter, or filter then take two. Is the first method empty (A yes, B no)? How deep into the original ranking must you look to find two eligible passages?

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code | ChatGPT Codex | Required answer |
| --- | --- | --- |
| A 5 | A 5 | A 5 |

The first two candidates both disappear. P3 supplies one eligible hit and only rank five supplies the second.

Each contestant has 10 of 10 points. Award yourself one point only for both the decision and the number. [Play the rounds](../../Contest.md) or check the [recorded answers](../../results/score.png).

</details>

## Reproduce the C# comparison

From the repository root, prepare the [Release build and optional subscription sessions](../../AgentRuns.md). Chapter 9 selects this project. These previews show the instruction before you send it. Add `-Live` only to the last two commands for an actual service request.

```powershell
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 9 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 9 -Full
```

### How did the search lose P4?

The C# fixture uses a different set of passages. P4 is eligible here. In the X trial, three passages receive scores and the winner falls outside the caller’s scope. Checking scope first leaves two passages to score and returns P4.

![The two command events agree on 1 case. In the X trial, three passages receive scores and the winner falls outside the caller’s scope. Checking scope first leaves two passages to score and returns P4.](runs/paired.png)

If P4 disappears even after filtering, check the query and the score cutoff. The words “digital board” never occur in P4, so literal matching misses it. The assigned vector clears the cutoff, but a display might still lack the pen input the caller needs.

The chapter view above selects actual rows from the complete 30-case run. Open the two records below for each case. The viewer displays the clients’ tool events. Only the separate prediction round earns a point.

<details>
<summary>Claude Code · default · command, result and text</summary>

![Claude Code default result. Filtering after ranking scores three passages and abstains. Filtering first scores two and returns P4 in all three trials.](runs/default-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build
B17
  Literal -> [P4] B17 has an electronic display.
  Cosine -> [P4] B17 has an electronic display.
digital board
  Literal -> abstain
  Cosine -> [P4] B17 has an electronic display.
catering
  Literal -> abstain
  Cosine -> abstain
X | filter after top 1: abstain (3 scored) | filter before: P4 (2 scored)
Old | filter after top 1: abstain (3 scored) | filter before: P4 (2 scored)
Future | filter after top 1: abstain (3 scored) | filter before: P4 (2 scored)
Exit 0
09/default PASS Scope X | filter after ranking abstain | before P4
```

</details>

<details>
<summary>ChatGPT Codex · default · command, result and text</summary>

![ChatGPT Codex default result. Filtering after ranking scores three passages and abstains. Filtering first scores two and returns P4 in all three trials.](runs/default-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build
B17
  Literal -> [P4] B17 has an electronic display.
  Cosine -> [P4] B17 has an electronic display.
digital board
  Literal -> abstain
  Cosine -> [P4] B17 has an electronic display.
catering
  Literal -> abstain
  Cosine -> abstain
X | filter after top 1: abstain (3 scored) | filter before: P4 (2 scored)
Old | filter after top 1: abstain (3 scored) | filter before: P4 (2 scored)
Future | filter after top 1: abstain (3 scored) | filter before: P4 (2 scored)
Exit 0
09/default PASS Scope X | filter after ranking abstain | before P4
```

</details>

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build`

![Filtering after ranking scores three passages and abstains. Filtering first scores two and returns P4 in all three trials.](runs/default.png)

<details>
<summary>Read the output as text</summary>

```text
B17
  Literal -> [P4] B17 has an electronic display.
  Cosine -> [P4] B17 has an electronic display.
digital board
  Literal -> abstain
  Cosine -> [P4] B17 has an electronic display.
catering
  Literal -> abstain
  Cosine -> abstain
X | filter after top 1: abstain (3 scored) | filter before: P4 (2 scored)
Old | filter after top 1: abstain (3 scored) | filter before: P4 (2 scored)
Future | filter after top 1: abstain (3 scored) | filter before: P4 (2 scored)
```

</details>
