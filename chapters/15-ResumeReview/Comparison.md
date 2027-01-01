# Did M7 already happen?

Run `dotnet run -c Release` here. In [Program.cs](Program.cs), `CompareRecovery` restores the same two files before each policy runs. The workflow checkpoint, a saved description of local progress, says the move is unfinished. The booking ledger already contains one receipt for moving the review to Birch at 13:00.

Predict what changes if the organizer’s approval expires between the crash and the restart.

## Follow the two recovery attempts

The number after each outcome counts receipts in the file after recovery.

```text
before expiry | checkpoint=Submitted/2 | receipt check=Confirmed/1
at expiry | checkpoint=Expired/1 | receipt check=Confirmed/1
```

Both paths check the saved format, completion flag and expiration before allowing a new submission. Both use the same append operation. In this exercise every submission creates a receipt, even if its identifier repeats.

- `ReplayFromCheckpoint` treats an unfinished step as work to do again. Before expiry it submits M7 a second time. At expiry it declines to submit, but leaves the workflow unfinished despite the existing receipt.
- `Resume` asks a different question first. Does the service already have a receipt for this operation **and** the exact approved move? If so, it marks local progress complete. Expiration prevents a new submission and still permits recognition of the earlier one.

## Decide what evidence is enough

A receipt for Birch cannot settle an altered request for Oak. The conflict case keeps the ledger at one. With an empty ledger, the same clock boundary blocks a fresh move. An unsupported checkpoint version stops recovery before its fields can direct an action. Repeating completed work takes the local fast path.

The receipt check adds a ledger read and requires a stable identifier across restarts. It buys a way to distinguish a lost reply from an absent move. A lookup followed by an append is safe here only because one writer owns these temporary files, file writes complete and absence is definitive. Two workers could both observe absence. A real service would need to enforce a single effect for a given identifier and payload or expose another conditional write guarantee. If the service cannot rule out a pending move, defer another submission.

Run again to rebuild the files. The [policy revision exercise](Solution.md) changes the rules for new work. Predict which old receipt the host can still recognize.

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build`

![Replaying M7 before expiry produces two receipts. Checking the ledger confirms the original move with one receipt before and at expiry.](runs/default.png)

<details>
<summary>Read the output as text</summary>

```text
before expiry | checkpoint=Submitted/2 | receipt check=Confirmed/1
at expiry | checkpoint=Expired/1 | receipt check=Confirmed/1
Simulated crash after M7 committed, before the checkpoint advanced.
Confirmed         receipts=1
AlreadyComplete   receipts=1
Expired           receipts=0
Submitted         receipts=1
AlreadyComplete   receipts=1
Incompatible      receipts=1
Conflict          receipts=1
```

</details>
