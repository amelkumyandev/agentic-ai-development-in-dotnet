# Chapter 7. Connect a tool through the Model Context Protocol

The directory still recognizes Cedar. Its tool still answers to `inventory`. What can the host know before giving it the room name? [Play Round 07 and compare the results](Comparison.md).

## Start here

Use the .NET 11 SDK in this folder. The first restore needs the locked packages from NuGet or a populated cache. ModelContextProtocol.Core 2.5.0 runs a real [Model Context Protocol (MCP) client and server](https://learn.microsoft.com/en-us/dotnet/ai/get-started-mcp) over standard input and output. Every directory record is synthetic. No provider, credential, real calendar or network listener is required.

```sh
dotnet restore --locked-mode
dotnet run -c Release
```

Start with `listed`, then read each pair as attempted calls and outcome. Compare the `purpose` and `schema` rows. Which change could slip past a test that checks only whether Cedar came back? The starter ends with a rename. The separate scored round keeps the name fixed.

[Program.cs](Program.cs) selects each case, starts only the adjacent application executable and checks tools and replies. [Transport.cs](Transport.cs) compares a real child with a local HTTP handler, isolates a line parser and controls a paused read in a fresh child. Use these commands in this order or run one independently.

```sh
dotnet run -c Release -- boundary
dotnet run -c Release -- transport
dotnet run -c Release -- streams
dotnet run -c Release -- permit
dotnet run -c Release -- result
dotnet run -c Release -- timeout
dotnet run -c Release -- exercise
dotnet run -c Release -- round
```

[Delegation.cs](Delegation.cs) represents recipients and permissions as local records. No tokens are acquired. The restart in [Program.cs](Program.cs) compares stored permission with discovery on a new connection. [Catalog.cs](Catalog.cs) counts omissions across five labeled requests before and after a catalog change.

```sh
dotnet run -c Release -- audience
dotnet run -c Release -- identity
dotnet run -c Release -- scope
dotnet run -c Release -- consent
dotnet run -c Release -- restart
dotnet run -c Release -- caller
dotnet run -c Release -- rank
dotnet run -c Release -- recall
dotnet run -c Release -- all
```

## Find the missing tool

In `rank`, compare `board inventory` under both filter orders. If the only slot goes to a forbidden tool, what promotes the runner-up? In `recall`, hold the shortlist at two places and add one brochure. Predict the question that loses its labeled tool even though no existing score changed. Check the [five labels in Catalog.cs](Catalog.cs) before opening the [miss lists](runs/recall.txt).

## Reset and exercise

Each run starts with new records, catalogs and child processes. Wait for completion and run `all` again. The output must repeat. Assertions throw on a mismatch. An unknown mode exits with code 2. A separate cancellation deadline bounds client work. It cannot guarantee that every operating system operation completes within that interval.

Run `dotnet run -c Release -- exercise` to change only the room parameter from string to integer and back again. Before running, predict the tools listed, calls attempted and successful Cedar replies in each row. Can two policies have the same number of successes and different call counts? [Check the worked solution](Solution.md).

## Run through both coding tools

From the repository root, build the project, verify all 17 results, then preview the two identical tasks. The [subscription guide](../../AgentRuns.md) explains the separate live step and how to check the tool events.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 7
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 7 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 7 -Full
```

[All projects](../../README.md) · [Round 07 and evidence](Comparison.md) · [Worked solution](Solution.md) · [Chapter 8. Approval for one specific action](../08-ApprovalDesk/)
