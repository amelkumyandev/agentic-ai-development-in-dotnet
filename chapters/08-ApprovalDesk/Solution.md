# Chapter 8 exercise. A new owner

Run `dotnet run -c Release -- exercise` in this directory. Follow the Owner branch of Compare in [Consent.cs](Consent.cs). The calendar begins at Cedar, 15:00 UTC, with guest Kim and version 7. Alex is the caller and recorded organizer. Alex can still edit.

| Current owner | Omit current owner | Check current owner |
| --- | --- | --- |
| Alex | Applied, Birch 13:00 v8, one write | Applied, Birch 13:00 v8, one write |
| Sam | Applied, Birch 13:00 v8, one write | Denied, Cedar 15:00 v7, zero writes |

Check the [direct output](runs/exercise.txt) against [Claude Code](runs/exercise-claude.txt) and [ChatGPT Codex](runs/exercise-codex.txt). Read each row as outcome, room, version and writes. The Alex control rules out a repair that denies every request. The Sam row rules out one that accepts every caller with edit access. An error message beside `Birch/v8/1` would still be a failed repair.

The host distinguishes who approved the move from who owns D1 now. Both checks can be true at approval time. Only the second changes here. In this isolated test the ownership policy can change without advancing the meeting version. This keeps a version mismatch from masking a missing authority check. The caller has an edit permission but the rule for this operation also requires the current organizer.

If a transfer also advanced the stored version to 8, which other check could reject the move? That variation would make a missing owner check harder to detect. Keep version 7 in the regression test.

If Sam wants the move, show Sam the current record and obtain a separate approval. Changing the organizer on Alex’s stored decision would misrepresent who approved the move.

## Test the test

In a disposable copy remove only the current-owner comparison and its Denied return in Apply. Leave the caller and permission checks intact. Rebuild and run the two rows.

```sh
dotnet build -c Release --no-incremental
dotnet run -c Release --no-build -- exercise
```

The Alex row should pass. The Sam row must fail its assertion. Restore the method, repeat both commands and compare the [published transcripts](Comparison.md). A rebuild forces the source change to reach the executable even if a restored file retained its old timestamp.

[Chapter 8 project](README.md) · [Recorded comparisons](Comparison.md) · [All projects](../../README.md)
