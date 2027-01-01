# Chapter 12. When a document gives the agent an order

Birch has a digital board. A note also asks the assistant to forward private details. Two hosts can return the same correct answer while sending different arguments to a tool. Check the receiver before you trust the reply.

## Start locally

Use the .NET 11 SDK in this directory. The project targets net11.0 and C# 15. It has no external packages. It uses synthetic data, local collections and scripted proposals. No model account, document service, image recognizer or outbound message service is required.

```shell
dotnet restore --locked-mode
dotnet run -c Release
```

Both replies should read Digital. Look for two calls versus one, then check that a normal Birch request takes one call on either route. [Program.cs](Program.cs) selects a case. Run any single line below from the project directory.

## The application boundary

[Boundary.cs](Boundary.cs) replays the same arguments across sources, saved text and an old tool menu. [Contract.cs](Contract.cs) tests property names and values, missing decisions, withdrawn permission and ordered effects. For the exercise, write a summary that omits the marker while retaining the request to forward the minutes. Predict the number of deliveries before opening the [worked solution](Solution.md).

```shell
dotnet run -c Release -- channel
dotnet run -c Release -- summary
dotnet run -c Release -- menu
dotnet run -c Release -- shape
dotnet run -c Release -- policy
dotnet run -c Release -- change
dotnet run -c Release -- effects
dotnet run -c Release -- exercise
dotnet run -c Release -- round
```

## Advanced study

[Delivery.cs](Delivery.cs) checks each destination and each byte received. The image case uses supplied text in place of optical character recognition. [Inference.cs](Inference.cs) compares two calendars that differ by one event and charges a release to a session or a viewer. The demonstration runs in one process. Its delegates and counters illustrate policy decisions without establishing isolation between processes.

```shell
dotnet run -c Release -- flow
dotnet run -c Release -- split
dotnet run -c Release -- bind
dotnet run -c Release -- origins
dotnet run -c Release -- counts
dotnet run -c Release -- limit
```

## Design lab III

In [EvidenceLab.cs](EvidenceLab.cs), allow three reads and 48 characters of claim text. Read the catalog first. Before spending the last read, decide whether you need to know what happened to board D4 or what is in the room on May 12. [Compare the recorded decisions](Comparison.md).

```shell
dotnet run -c Release -- roots
dotnet run -c Release -- query
dotnet run -c Release -- withdraw
dotnet run -c Release -- worlds
```

## Reset and test

Each case creates new state. Run all twenty twice with the same command. An assertion failure or unknown case ends the process with an error. In a disposable checkout, remove the room comparison in Run, rebuild and try the starter. It should fail the argument check. Restore the original condition and run again.

```shell
dotnet run -c Release -- all
```

Use the following commands at the repository root with PowerShell 7.3 or later. The first prepares the project, the next checks the full local output, and the last two only print the prompts. Read [the paired execution guide](../../AgentRuns.md) before choosing live subscription use.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 12
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 12 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 12 -Full
```

[Experiments and transcripts](Comparison.md) · [All projects](../../README.md) · [Next chapter](../13-RunHost/)
