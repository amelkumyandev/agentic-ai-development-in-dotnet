# Chapter 11. Memory across sessions

Alex saved Digital as a standing preference. For meeting M7 Alex asks for Whiteboard. Which board should the host use for M8? [Play Round 11](Comparison.md) before `portable`, `all` or `round`. Each prints the replay of the prediction question.

## Start with a single meeting

From this folder use the .NET 11 SDK. [PreferenceStore](PreferenceStore.csproj) targets net11.0 and C# 15. The lock file fixes Microsoft.EntityFrameworkCore.SqlServer at 11.0.1 and records transitive dependencies. The first restore may need NuGet access. Once restored, the examples use only local synthetic data. No model, calendar or subscription is required.

```sh
dotnet restore --locked-mode
dotnet run -c Release
```

The first row repeats Digital. In the second, both policies select Whiteboard today. Compare their choices tomorrow. [Comparison.cs](Comparison.cs) checks permitted writes, account and meeting identifiers, the source of each instruction and the order of competing edits. The caller supplies an authenticated account and an unambiguous sequence.

**Without SQL Server**, run `dotnet run -c Release -- portable` in this directory for all nineteen database-free cases. The `sql` and `all` commands and the full comparison runner require Windows with SQL Server Express LocalDB. The starter works without it.

```sh
dotnet run -c Release -- consent
dotnet run -c Release -- scope
dotnet run -c Release -- precedence
```

## Cross a process boundary

[Sessions.cs](Sessions.cs) creates a new temporary directory per file experiment. The restart mode launches the same assembly with the dotnet host, gives the child the temporary path and waits up to 15 seconds. The process has a new dictionary. Alex and Sam have independent records. The fixed clock starts at 09:00 UTC on 4 June 2026. Alex’s permission ends exactly one day later. File storage assumes trusted local metadata and one writer. It is a teaching fixture with no encryption or crash recovery.

```sh
dotnet run -c Release -- restart
dotnet run -c Release -- isolate
dotnet run -c Release -- expiry
```

**Exercise.** Warm the cache for Alex and Sam. Alex changes Digital to Paper and then deletes the preference. The assistant still suggests Paper. Which invalidation did it miss? Trace three versions on paper. Keep every cached value, remove Alex after each change, then skip only the second removal. Mark when each path reads the file. Check the [worked solution](Solution.md).

```sh
dotnet run -c Release -- exercise
dotnet run -c Release -- payload
dotnet run -c Release -- round
```

The payload test compares serialized JSON strings locally. The last command calculates Round 11 under the original interval rules. The published scores come from the recorded predictions.

## Ask what was known on Wednesday

[History.cs](History.cs) separates the day in question from the date of the evidence available to answer it. A Friday entry applies from Monday. A later correction shortens the interval. The business case needs no database.

```sh
dotnet run -c Release -- effective
dotnet run -c Release -- asof
dotnet run -c Release -- order
dotnet run -c Release -- business
```

The `sql` case needs **Windows with SQL Server Express LocalDB** and permission to create and drop a database in the default `MSSQLLocalDB` instance. [Temporal.cs](Temporal.cs) creates a unique `PreferenceStudy_` database. It saves two versions, reads both through EF Core and checks deletion in `finally`. The recorded LocalDB version was 17.0.4025.3. Abrupt termination can leave temporary files or the study database behind.

Keep the business date at 4 June. At which snapshot does Digital stop applying? Compare the `as of` and `as of + day` columns. SQL Server supplies the snapshot times from its own clock. The June dates describe Alex’s preference.

```sh
dotnet run -c Release -- sql
```

## Follow all the copies

[Derived.cs](Derived.cs) checks a summary, a cached answer, a small vector search, late updates, request contents, independent observations and the withdrawal of a derived suggestion. Three short histories use their own versions and clocks. The examples model eligibility and do not demonstrate secure erasure. The two JSON readers deliberately differ. The payload case omits a missing board. The request case sends the property with a null value.

```sh
dotnet run -c Release -- copies
dotnet run -c Release -- delayed
dotnet run -c Release -- request
dotnet run -c Release -- roots
dotnet run -c Release -- retract
```

## Repeat and reset

[Program.cs](Program.cs) dispatches the cases. Each new invocation recreates the scenarios. The file tests clean up their temporary directory on exit. Exit 0 means the selected assertions passed, including the counterexamples. An unknown mode returns 2. Use the first command for nineteen cases without a database. The second adds the LocalDB experiment.

```sh
dotnet run -c Release -- portable
dotnet run -c Release -- all
```

From the repository root, use PowerShell 7.3 or later. The first command builds the chapter and runs the starter. The second compares all twenty transcripts and needs LocalDB. The last two commands preview the requests for both clients. See [subscription runs](../../AgentRuns.md) before choosing live execution. The recorded configuration used Windows x64, SDK 11.0.101, .NET 11.0.1 and Release.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 11
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 11 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 11 -Full
```

[All projects](../../README.md) · [Round 11 and evidence](Comparison.md) · [Worked solution](Solution.md) · [Chapter 12. When a document gives the agent an order](../12-EvidenceBoundary/)
