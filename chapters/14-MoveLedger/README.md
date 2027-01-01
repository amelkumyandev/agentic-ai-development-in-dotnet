# Chapter 14. A write whose reply was lost

A caller asks to move D1 from Cedar to Birch at 13:00. The service commits the move. The caller hears nothing. Why would repeating a successful command get a rejection?

[Commands and results](Comparison.md) · [Entry point](Program.cs) · [Ledger](Ledger.cs) · [Project](MoveLedger.csproj)

From this directory with the .NET 11 SDK, restore the locked dependencies, then run the starter.

```shell
dotnet restore --locked-mode
dotnet run -c Release
```

Compare the two replays. Each booking reaches version 8 once. With no saved decision the old version fails. With a receipt the service can explain which command produced the change. A normal caller can stop after a confirmed lookup. Here we send again to test the service.

## Change one assumption

Run one mode at a time after the Release build. Substitute any name below for `publish`, or use `all` to run the twenty checks. Each run starts fresh. A failed assertion ends the process with a nonzero exit.

```shell
dotnet run -c Release --no-build -- publish
dotnet run -c Release --no-build -- all
```

| Cases | Check |
| --- | --- |
| [default, version, room, key, exercise](Comparison.cs) | Can another edit or a reused name change the meaning of a replay? |
| [loss, pending, consent, report, round](Comparison.cs) | Can the caller confirm a particular operation? When does its receipt expire? |
| [publish, rollback, relay, inbox, duplicate](Outbox.cs) | Interrupt a writer or relay and open the same [SQLite stores](Store.cs) from a fresh process. Count attempts and reminders separately. |
| [batch, identity](Partition.cs) | Model the partition boundary and an interrupted relay with a stable event ID. |
| [reverse, gap, history](Ordering.cs) | Deliver newer updates first, omit a version or repeat each event. |

Only the five SQLite cases launch child processes. They use Microsoft.Data.Sqlite.Core 11.0.1 with SQLitePCLRaw.bundle_e_sqlite3 3.0.5. Keep `dotnet` on PATH and allow local child processes and temporary files. The parent verifies an intentional exit code of 37, reopens each pair of files, starts recovery, checks the state again and removes its temporary directory. It runs uninterrupted controls as well. The child entry point is for the driver. Run the named cases above. These stops test application boundaries on local storage. A power failure, remote broker and competing relay instances are outside the experiment.

The other cases run in memory. The Cosmos DB examples model selected rules locally. There is no cloud account, calendar, email delivery or model call in this application. Package restore may need network access. The [two optional client runs](../../AgentRuns.md) are separate from the application.

**Exercise.** Send the same M7 for Oak. Can the caller get a success for a move that never happened? Check the original receipt, final room, replay and write count.

[Worked exercise](Solution.md) · [All chapters](../../README.md) · [Resume a long-running workflow](../15-ResumeReview/)

## Commands used in the chapter

Run these individually in the project directory. They build before running. The [recorded comparisons](Comparison.md) reuse the same Release binaries with `--no-build`.

```shell
dotnet run -c Release -- version
dotnet run -c Release -- room
dotnet run -c Release -- key
dotnet run -c Release -- exercise
dotnet run -c Release -- loss
dotnet run -c Release -- pending
dotnet run -c Release -- consent
dotnet run -c Release -- report
dotnet run -c Release -- round
dotnet run -c Release -- publish
dotnet run -c Release -- rollback
dotnet run -c Release -- relay
dotnet run -c Release -- inbox
dotnet run -c Release -- duplicate
dotnet run -c Release -- batch
dotnet run -c Release -- identity
dotnet run -c Release -- reverse
dotnet run -c Release -- gap
dotnet run -c Release -- history
```

From the repository root, the first command verifies this chapter. The second checks all twenty results. The last two preview the subscription prompts. See [client setup](../../AgentRuns.md) before enabling live requests.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 14
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 14 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 14 -Full
```
