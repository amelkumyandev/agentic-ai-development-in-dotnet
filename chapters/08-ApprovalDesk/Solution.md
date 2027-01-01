# Chapter 8 exercise. A new owner

Run `dotnet run -c Release -- exercise` in this directory. Follow the Owner branch of Compare in [Consent.cs](Consent.cs). The calendar begins at Cedar, 15:00 UTC, with guest Kim and version 7. Alex is the caller and recorded organizer. Alex can still edit.

| Current owner | Omit current owner | Check current owner |
| --- | --- | --- |
| Alex | Applied, Birch 13:00 v8, one write | Applied, Birch 13:00 v8, one write |
| Sam | Applied, Birch 13:00 v8, one write | Denied, Cedar 15:00 v7, zero writes |

The host distinguishes who approved the move from who owns D1 now. Both checks can be true at approval time. Only the second changes here. In this isolated test the ownership policy can change without advancing the meeting version. This keeps a version mismatch from masking a missing authority check. The caller has an edit permission but the rule for this operation also requires the current organizer.

If Sam wants the move, show Sam the current record and obtain a separate approval. Changing the organizer on Alex’s stored decision would misrepresent who approved the move.

## Test the test

In a disposable copy remove only the current-owner comparison and its Denied return in Apply. Leave the caller and permission checks intact. Rebuild and run the two rows.

```sh
dotnet build -c Release --no-incremental
dotnet run -c Release --no-build -- exercise
```

The Alex row should pass. The Sam row must fail its assertion. Restore the method, repeat both commands and compare the [published transcripts](Comparison.md). A rebuild forces the source change to reach the executable even if a restored file retained its old timestamp.
