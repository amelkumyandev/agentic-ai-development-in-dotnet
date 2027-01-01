# Chapter 6. Does a fresh agent session reset a tool?

Two runs ask the same question about the same note. Each run may read once. A new agent session has been created for the second question. Predict how many times its tool will open the note.

Run `dotnet run -c Release` here. In [Program.cs](Program.cs) the direct runner and the framework use the same scripted decisions, record contents and budgets. `CompareScope` then holds the framework constant and changes the lifetime of the tool object.

## Separate the framework from the policy

Each attempt enters `DirectoryScope.Read`. The scope counts a read only after admitting the source. A turn counts a decision by the script. A client call counts every entry to the scripted chat client, even when it immediately returns a stop message.

| Case | Both answers | Turns | Attempts | Reads | Direct client calls | Agent client calls |
| --- | --- | --- | --- | --- | --- | --- |
| Explicit note | Digital | 2 | 1 | 1 | 0 | 2 |
| Unclear note | Ask | 3 | 2 | 2 | 0 | 3 |
| Repeated inventory request | Limit | 3 | 3 | 2 | 0 | 4 |
| One read allowed | Limit | 2 | 2 | 1 | 0 | 3 |

The direct program calls the decision function itself. The framework uses a real session and a [function tool](https://learn.microsoft.com/en-us/agent-framework/agents/tools/function-tools) with a local client. A denial reaches the client once more to produce the stop message. The fourth call in the repeated-request case contributes no new decision. Counting calls as turns would overstate the amount of work the script chose.

## Hold the framework constant

The first session consumes its single read and returns Digital. Both second sessions get a new client and a new session. Each registers a delegate for `Read`. That delegate still targets a particular object.

| Object registered in session 2 | Answer | New attempts | New reads | Client calls |
| --- | --- | --- | --- | --- |
| Same object as session 1 | Limit | 1 | 0 | 2 |
| New scope with a fresh allowance | Digital | 1 | 1 | 2 |

The shared scope still contains the source name and has spent its allowance. The new session asks to read, reaches the existing guard and is denied. Its cumulative count remains one. Subtracting the first run’s count exposes the zero new reads. Creating a fresh scope restores one permitted read. Equal client-call counts conceal the difference.

## Choose the lifetime

If an allowance belongs to a request, create its scope when the request starts. If the policy limits a whole series across requests, resetting a counter on every session would defeat that policy. Name the owner first. Direct C# already implements this fixed decision sequence. The framework exercise earns its place when you need to test session and function integration. These observations describe the pinned packages and local client. They imply no provider charges or latency ranking. Rerunning the executable rebuilds both pairs.

## Claude Code vs. ChatGPT Codex · Round 06

A fresh session gets one read on paper, but how many will the tool actually grant?

**Play before looking.** The client makes two tool attempts in each of three sessions. A tool allows at most three reads over its lifetime. Is session three served under a shared lifetime (A yes, B no)? How many more reads succeed if each session gets a fresh tool?

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code | ChatGPT Codex | Required answer |
| --- | --- | --- |
| B 3 | B 3 | B 3 |

The shared tool grants two reads and then one. Independent tools grant six, three more than the shared tool.

Each contestant has 7 of 7 points. Award yourself one point only for both the decision and the number. [Play the rounds](../../Contest.md) or check the [recorded answers](../../results/score.png).

</details>

## Reproduce the C# comparison

From the repository root, prepare the [Release build and optional subscription sessions](../../AgentRuns.md). Chapter 6 selects this project. These previews show the instruction before you send it. Add `-Live` only to the last two commands for an actual service request.

```powershell
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 6 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 6 -Full
```

### Whose allowance did session two spend?

Both second sessions make two calls to the scripted client. The shared tool returns Limit without a new read, while the fresh tool spends one read and returns Digital.

![The two command events agree on 1 case. Both second sessions make two calls to the scripted client. The shared tool returns Limit without a new read, while the fresh tool spends one read and returns Digital.](runs/paired.png)

If both tools appear to read once, subtract the count at the end of the first session from the shared tool’s final count. That first read still belongs to session one. Those counts expose reuse but cannot decide whether an allowance should span sessions.

The chapter view above selects actual rows from the complete 30-case run. Open the two records below for each case. The viewer displays the clients’ tool events. Only the separate prediction round earns a point.

<details>
<summary>Claude Code · default · command, result and text</summary>

![Claude Code default result. Both second sessions make two client calls. A shared scope stops without reading. A fresh scope reads once and answers Digital.](runs/default-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/06-FrameworkRoute] dotnet run -c Release --no-build
explicit note | direct Outcome { Answer = Digital, Turns = 2, Attempts = 1, Reads = 1 } | chat calls 0
explicit note | agent Outcome { Answer = Digital, Turns = 2, Attempts = 1, Reads = 1 } | chat calls 2
unclear note | direct Outcome { Answer = Ask, Turns = 3, Attempts = 2, Reads = 2 } | chat calls 0
unclear note | agent Outcome { Answer = Ask, Turns = 3, Attempts = 2, Reads = 2 } | chat calls 3
extra read | direct Outcome { Answer = Limit, Turns = 3, Attempts = 3, Reads = 2 } | chat calls 0
extra read | agent Outcome { Answer = Limit, Turns = 3, Attempts = 3, Reads = 2 } | chat calls 4
one read | direct Outcome { Answer = Limit, Turns = 2, Attempts = 2, Reads = 1 } | chat calls 0
one read | agent Outcome { Answer = Limit, Turns = 2, Attempts = 2, Reads = 1 } | chat calls 3
shared tool | session 2 -> Limit | attempts 1 | reads 0 | chat calls 2
fresh tool | session 2 -> Digital | attempts 1 | reads 1 | chat calls 2
Exit 0
06/default PASS Session 2 | shared Limit | fresh Digital
```

</details>

<details>
<summary>ChatGPT Codex · default · command, result and text</summary>

![ChatGPT Codex default result. Both second sessions make two client calls. A shared scope stops without reading. A fresh scope reads once and answers Digital.](runs/default-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/06-FrameworkRoute] dotnet run -c Release --no-build
explicit note | direct Outcome { Answer = Digital, Turns = 2, Attempts = 1, Reads = 1 } | chat calls 0
explicit note | agent Outcome { Answer = Digital, Turns = 2, Attempts = 1, Reads = 1 } | chat calls 2
unclear note | direct Outcome { Answer = Ask, Turns = 3, Attempts = 2, Reads = 2 } | chat calls 0
unclear note | agent Outcome { Answer = Ask, Turns = 3, Attempts = 2, Reads = 2 } | chat calls 3
extra read | direct Outcome { Answer = Limit, Turns = 3, Attempts = 3, Reads = 2 } | chat calls 0
extra read | agent Outcome { Answer = Limit, Turns = 3, Attempts = 3, Reads = 2 } | chat calls 4
one read | direct Outcome { Answer = Limit, Turns = 2, Attempts = 2, Reads = 1 } | chat calls 0
one read | agent Outcome { Answer = Limit, Turns = 2, Attempts = 2, Reads = 1 } | chat calls 3
shared tool | session 2 -> Limit | attempts 1 | reads 0 | chat calls 2
fresh tool | session 2 -> Digital | attempts 1 | reads 1 | chat calls 2
Exit 0
06/default PASS Session 2 | shared Limit | fresh Digital
```

</details>

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build`

![Both second sessions make two client calls. A shared scope stops without reading. A fresh scope reads once and answers Digital.](runs/default.png)

<details>
<summary>Read the output as text</summary>

```text
explicit note | direct Outcome { Answer = Digital, Turns = 2, Attempts = 1, Reads = 1 } | chat calls 0
explicit note | agent Outcome { Answer = Digital, Turns = 2, Attempts = 1, Reads = 1 } | chat calls 2
unclear note | direct Outcome { Answer = Ask, Turns = 3, Attempts = 2, Reads = 2 } | chat calls 0
unclear note | agent Outcome { Answer = Ask, Turns = 3, Attempts = 2, Reads = 2 } | chat calls 3
extra read | direct Outcome { Answer = Limit, Turns = 3, Attempts = 3, Reads = 2 } | chat calls 0
extra read | agent Outcome { Answer = Limit, Turns = 3, Attempts = 3, Reads = 2 } | chat calls 4
one read | direct Outcome { Answer = Limit, Turns = 2, Attempts = 2, Reads = 1 } | chat calls 0
one read | agent Outcome { Answer = Limit, Turns = 2, Attempts = 2, Reads = 1 } | chat calls 3
shared tool | session 2 -> Limit | attempts 1 | reads 0 | chat calls 2
fresh tool | session 2 -> Digital | attempts 1 | reads 1 | chat calls 2
```

</details>
