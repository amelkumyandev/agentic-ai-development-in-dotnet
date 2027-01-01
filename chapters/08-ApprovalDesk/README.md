# Chapter 8. Approval for one specific action

Alex approved Birch at 13:00. The proposed move still says Birch at 13:00, but the guest has changed. What exactly would your program save? [Play Round 08 and inspect both clients](Comparison.md).

## Start in this directory

Use the .NET 11 SDK. The first restore needs access to the locked packages or a local cache. The in-memory calendar uses fictional participants. A local database exercises real write conflicts. No hosted model, identity provider or external calendar is involved.

```sh
dotnet restore --locked-mode
dotnet run -c Release
```

The starter applies the exact proposal. A changed room, time or guest slips through when proposal comparison is omitted. With it, all three leave Cedar at version 7 with zero writes. Counts describe the new writes in that trial.

[Program.cs](Program.cs) selects the fixture. [Consent.cs](Consent.cs) compares the organizer’s preview, host checks, validity interval, replies, replay, retained evidence, ownership transfer and the separate scored question. The clock uses UTC. The contest uses its own five-minute window.

```sh
dotnet run -c Release -- preview
dotnet run -c Release -- authority
dotnet run -c Release -- window
dotnet run -c Release -- outcomes
dotnet run -c Release -- replay
dotnet run -c Release -- audit
dotnet run -c Release -- exercise
dotnet run -c Release -- round
```

## Concurrent changes

[Store.cs](Store.cs) uses [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/saving/concurrency). The following cases share an open SQLite connection within each trial. The program controls which edit happens first. A new trial starts from Cedar at version 6.

```sh
dotnet run -c Release -- race
dotnet run -c Release -- token
dotnet run -c Release -- conflict
dotnet run -c Release -- recovery
```

The separate `sql` command uses a real [SQL Server Express LocalDB](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb) instance on Windows. It can start the current user’s automatic `(localdb)\MSSQLLocalDB` instance. It uses integrated authentication and a connection-local temporary table in tempdb. Closing the nonpooled connection releases that table. There is no connection string to supply. The first start can take longer, so run this command once before the complete comparison runner, which limits each case to 60 seconds.

```sh
dotnet run -c Release -- sql
```

## Delegation and Part II lab

[Delegation.cs](Delegation.cs) compares membership of entire moves with separate fields and tests whether one invalid item can leave a partial batch. [RouteLab.cs](RouteLab.cs) ranks synthetic descriptions in a 100-tool catalog. Twenty fixed requests get at most two proposed inspections each. The second opinion is scripted. No live reviewer chooses a room.

```sh
dotnet run -c Release -- pairs
dotnet run -c Release -- batch
dotnet run -c Release -- lab
dotnet run -c Release -- trace
dotnet run -c Release -- switchroom
```

## Reset and exercise

Use `portable` for all eighteen cases without LocalDB. Use `all` for all nineteen with LocalDB. Every run creates fresh calendars and isolated database fixtures. Run your chosen command twice. The output should repeat. An unexpected result throws. An unknown mode exits with code 2.

```sh
dotnet run -c Release -- portable
dotnet run -c Release -- all
```

Transfer ownership from Alex to Sam while leaving the proposal, caller, edit permission, version and clock unchanged. Predict the answer and write count. The `exercise` command isolates that change. [Check the worked solution and test the assertion](Solution.md).

## Compare the coding clients

From the repository root, the first command builds the project and checks the starter. The second runs all nineteen comparisons, including LocalDB. The final two preview the identical instruction. See [the subscription guide](../../AgentRuns.md) before adding `-Live` for a real service request.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 8
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 8 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 8 -Full
```

[All projects](../../README.md)    [Next chapter. Retrieve evidence the user may see](../09-PolicySearch/)
