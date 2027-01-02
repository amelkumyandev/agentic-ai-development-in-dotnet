# MoveReceipt

At 12:07 the organizer asks to move a 15:00 meeting. Birch is free at 13:00. The organizer approves the move, but the reply to M7 disappears. What can you promise before checking the calendar? [Play Round 00](Comparison.md) before opening the results.

[MoveReceipt](Program.cs) accepts a supplied status for operation M7 and chooses the next step. The example makes no booking, network request or model call. It tests a decision a real host could make **after** obtaining a trustworthy status.

From this directory, with .NET SDK 11.0.101 installed, run

```shell
dotnet run -c Release
```

The starter checks four inputs. A failed check stops the program with a nonzero exit code.

| Status supplied for M7 | Next step | Reason |
| --- | --- | --- |
| `Committed` | `ReportMoved` | The service confirms the move to 13:00. |
| `SlotTaken` | `RecheckAvailability` | This move failed. The original 15:00 reservation still holds. |
| `Unknown` | `PauseForReview` | Either history could explain the lost reply. |
| `999` | `PauseForReview` | The application has no rule that confirms this numeric status. |

The comparison enumerates only the three named statuses. The fourth check belongs to the starter. Each run starts fresh.

Run `dotnet run -c Release -- compare` for the [paired checks, screenshots and analysis](Comparison.md).

Follow the organizer to [Chapter 1](../../chapters/01-RouteChoice/) to decide when a workflow has enough information to act.
