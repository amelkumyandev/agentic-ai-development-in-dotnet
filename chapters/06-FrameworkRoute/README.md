# Chapter 6. The same task in Microsoft Agent Framework

A second conversation starts with a new client, a new session and a read allowance of one. Why can its first request still fail? [Play Round 06](Comparison.md) before running `round`. The contest changes the setup to three sessions and a lifetime allowance of three reads.

## Start here

Open this folder with the .NET 11 SDK. The first restore needs the locked dependencies from NuGet or a local cache. There is no remote model or live room service. The code constructs real framework agents with scripted chat clients.

```sh
dotnet restore --locked-mode
dotnet run -c Release
```

The shared tool has spent its one read. A fresh target lets the second session read once. Each execution builds fresh in-memory fixtures. A failed check terminates with an error. An unknown mode exits with code 2.

[Program.cs](Program.cs) selects the case. [Routes.cs](Routes.cs) contains the direct loop, the agent, the message and middleware probes, the [exercise](Solution.md) and an independent replay of the scored question.

```sh
dotnet run -c Release -- direct
dotnet run -c Release -- messages
dotnet run -c Release -- middleware
dotnet run -c Release -- exercise
dotnet run -c Release -- round
```

[Attempts.cs](Attempts.cs) moves a quota across a real client wrapper. Its endpoint and clock are synthetic. The capacity case schedules two sends with a semaphore and explicit signals. [Proposals.cs](Proposals.cs) tests application decisions using local records and a scripted reviewer. These are host policies, independent of framework defaults.

```sh
dotnet run -c Release -- order
dotnet run -c Release -- repeat
dotnet run -c Release -- capacity
dotnet run -c Release -- deadline
dotnet run -c Release -- keys
dotnet run -c Release -- recheck
dotnet run -c Release -- critique
dotnet run -c Release -- repair
dotnet run -c Release -- all
```

## Exercise. Does one fewer read save a chat call?

For the vague note, predict the answer, decisions, tool entries, successful reads and chat calls with a two-read limit. Lower it to one. Then keep that limit and swap in the clear note. Run `dotnet run -c Release -- exercise` and check which change saved a chat call in the [worked solution](Solution.md).

## Reset and verify

Exchange the two middleware registrations in a disposable copy and rerun `middleware`. The exact trace assertion should fail. Restore the registrations, rebuild and run `all` twice. The output should repeat. No booking, grant or conversation survives the process.

## Run through both coding tools

In the repository root the first command prepares this project and runs the starter. The second compares all 14 complete outputs. The last two commands preview the common task. See the [subscription guide](../../AgentRuns.md) before adding `-Live` to send a request.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 6
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 6 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 6 -Full
```

The recorded run used Windows x64, SDK 11.0.101, .NET 11.0.1, net11.0, C# 15, Release and PowerShell 7.7.0. [FrameworkRoute.csproj](FrameworkRoute.csproj) requests Microsoft.Agents.AI 1.29.0. [The lock file](packages.lock.json) resolves Microsoft.Extensions.AI 11.0.1. Recheck the observed callback order and client counts when upgrading.

Microsoft references cover the [agent pipeline](https://learn.microsoft.com/en-us/agent-framework/agents/agent-pipeline), [function tools](https://learn.microsoft.com/en-us/agent-framework/agents/tools/function-tools), [middleware](https://learn.microsoft.com/en-us/agent-framework/agents/middleware/), [chat clients](https://learn.microsoft.com/en-us/dotnet/ai/ichatclient), [retries](https://learn.microsoft.com/en-us/azure/architecture/patterns/retry) and [cache reuse](https://learn.microsoft.com/en-us/azure/architecture/patterns/cache-aside).

[All projects](../../README.md) · [Round 06 and evidence](Comparison.md) · [Worked solution](Solution.md) · [Chapter 7. Connect a tool through the Model Context Protocol](../07-DirectoryBridge/)
