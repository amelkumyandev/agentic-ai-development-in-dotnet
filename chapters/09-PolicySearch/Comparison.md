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
