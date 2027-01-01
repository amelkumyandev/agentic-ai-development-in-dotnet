# What can we report after a lost reply?

Run `dotnet run -c Release -- compare` in this folder. [Program.cs](Program.cs) compares an optimistic claim with a check of the status supplied for the same operation M7. These are fixture values. No real booking is made.

For Committed, both paths can say the meeting moved. For SlotTaken, the optimistic reply sends the organizer to a room they do not hold. The checked path looks for availability again. For Unknown, the original and desired states are both possible. Reporting success would erase that uncertainty, and repeating the move could duplicate an effect. The checked path pauses.

The lookup adds work and depends on a service that can identify this specific request. A confirmed synchronous receipt would already supply the missing evidence. A room that happens to be free cannot do that. Run again to reset.

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build -- compare`

![Only the committed operation justifies reporting a move.](runs/compare.png)

<details>
<summary>Read the output as text</summary>

```text
Unknown     assume=ReportMoved lookup=PauseForReview
Committed   assume=ReportMoved lookup=ReportMoved
SlotTaken   assume=ReportMoved lookup=RecheckAvailability
```

</details>
