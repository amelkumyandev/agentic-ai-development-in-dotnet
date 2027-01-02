# Chapter 5. Tools as C# contracts

Can a valid answer come from the wrong request? Start with the duplicate key, then trace an access decision, a lost digit and a silent change of units. All directories, reservations, visit details and clocks are synthetic. The executable makes no model call and stores no booking. Launching another case resets it.

[Play Round 05](Comparison.md) before you inspect the boundary cases.

## Start with the ordinary build

In this folder, restore and run [RoomTools](RoomTools.csproj) with the .NET 11 SDK. The project targets `net11.0` and C# 15.

```sh
dotnet restore --locked-mode
dotnet run -c Release
```

[Program.cs](Program.cs) selects a mode. [Host.cs](Host.cs) tests the operation, caller, reply and [floor exercise](Solution.md). [Intervals.cs](Intervals.cs) tests an independent hourly calendar. [Frames.cs](Frames.cs) uses a separate visit message. [Contracts.cs](Contracts.cs) covers generated metadata and the published executable.

```sh
dotnet run -c Release -- surface
dotnet run -c Release -- schema
dotnet run -c Release -- scope
dotnet run -c Release -- result
dotnet run -c Release -- floor
dotnet run -c Release -- splits
dotnet run -c Release -- boundaries
dotnet run -c Release -- limits
dotnet run -c Release -- versions
dotnet run -c Release -- edges
```

## Exercise. Which floor did the caller ask for?

Cedar is on floor 2. One older reader rejects new fields and another drops them. The extension checks the requested floor. Choose two floor values that distinguish all three readers using only the read counts. Then try omission, `null` and the string `"2"`. Run `dotnet run -c Release -- floor` and compare with the [worked solution](Solution.md).

## Publish and replay

From the repository root, prepare the ordinary and fully trimmed builds with PowerShell 7.3 or later. The [verification script](../../Verify.ps1) selects the local runtime identifier and launches the child test. Restore requires access to the runtime and linker packs on the first run. Use a supported self-contained deployment platform. The recorded run used win-x64, SDK 11.0.101, .NET 11.0.1, net11.0, C# 15 and PowerShell 7.7.0.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 5
```

To reproduce just the publish step on Windows x64, run this command from the chapter folder.

```powershell
dotnet publish -r win-x64 -c Release --self-contained true `
  -p:PublishTrimmed=true -p:TrimMode=full `
  --artifacts-path obj/trim -o bin/trimmed
```

With both builds ready, run the child check and then the full suite from this folder.

```sh
dotnet run -c Release -- publish
dotnet run -c Release -- all
```

The parent launches the trimmed executable with `probe`, checks its exit and compares the complete output with a regular replay. This run tests full trimming. Native ahead-of-time (AOT) compilation was not tested. A missing binary is a setup error. Rerun verification after any change. Try removing the carry of unread bytes in an experimental copy. The checks should fail before any comparison is accepted. Restore the line and rebuild both executables. Invalid modes return exit 2 and a failed assertion exits with an error.

## Run the identical checks through either tool

From the repository root, after verification, run the first command locally. The other two show the prompts. See the [subscription instructions](../../AgentRuns.md) before adding `-Live` to send a task. Each client runs the prepared binaries. No subscription is needed for the local comparisons.

```powershell
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 5 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 5 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 5 -Full
```

Microsoft documents [duplicate properties](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.jsonserializeroptions.allowduplicateproperties), [partial reads](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/use-utf8jsonreader), [source generation](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/source-generation) and [checked arithmetic](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/checked-and-unchecked). The policy, examples and counts here belong to this project.

[All projects](../../README.md) · [Round 05 and evidence](Comparison.md) · [Worked solution](Solution.md) · [Chapter 6. The same task in Microsoft Agent Framework](../06-FrameworkRoute/)
