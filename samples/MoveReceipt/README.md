# MoveReceipt

Suppose the reply to operation M7 was lost while moving a meeting from 15:00 to 13:00. The program tests the next step for three supplied outcomes of an authoritative lookup. It performs no network calls, simulates no service, and uses no AI model.

- `Committed` confirms the move to 13:00.
- `SlotTaken` means M7 definitively failed and the 15:00 reservation remains intact. Recheck availability before proposing another move.
- `Unknown` leaves the outcome unresolved. Pause for review. An unrecognized numeric status receives the same treatment.

From this directory, with .NET SDK 11.0.101 installed, run

```shell
dotnet run -c Release
```

Each line pairs an input with the decision the program checked. A mismatch throws an exception and ends the run with a nonzero exit code.

Run `dotnet run -c Release -- compare` for the [paired checks, screenshots and analysis](Comparison.md).
