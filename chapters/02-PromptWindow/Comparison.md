# Where does the first difference appear?

From this project directory run `dotnet run -c Release`. To isolate a pair, append `--` followed by the mode in the table. Rerun to reset. Each mode creates its own synthetic data and fails on a changed result.

| Mode | Simpler choice | Alternative | First difference |
| --- | --- | --- | --- |
| [tokens](Tokens.cs) | Count words | Encode the final text | Four words need eight tokens. Six positions are insufficient. |
| [starter](Prompt.cs) and [compare](Comparison.cs) | Keep recent positions | Keep required blocks | One extra position drops “Ask” from the tail. |
| [compare](Comparison.cs) | Reserve only the reply | Reserve the result too | An apparent 11 positions actually needs 13. |
| [sample](Sampling.cs) | Exponentiate directly | Subtract the maximum | Infinity divided by infinity becomes NaN. The shifted result is finite. |
| [sample](Sampling.cs) | Draw from all candidates | Restrict cumulative mass, then change temperature | The same draw selects Other, then Ask, then Find. |
| [compare](Comparison.cs) | Count valid strings | Check task and independent permission | Three parseable replies can conceal two errors and one prohibited dispatch. |
| [cache](Decoder.cs) | Read the full training row | Hide later positions | Including the future breaks the tie at room. |
| [cache](Decoder.cs) | Recompute each prefix | Retain unchanged pairs | Every checked logit agrees within 1e-12. Retaining stale pairs flips the preferred room. |
| [paths](Paths.cs) | Rank a spelling | Sum disjoint paths by action | The largest path has 0.40, but the two search paths carry 0.54. |

## Match the unit to the decision

Word counts work on the first short request and fail as soon as the vocabulary splits a name and a time. The model encoding and message envelope determine admission. A local tokenizer costs a vocabulary load and cannot discover hidden provider overhead. The tiny encoding intentionally makes each lost position visible. Keeping the latest words works for disposable history. Required instructions and tool exchanges need explicit boundaries.

## Separate model behavior from host behavior

The sampler demonstrates the mechanics of a fixed draw. A smaller nucleus discards options and a lower temperature concentrates weight on the leader. Neither checks evidence. In the separate scorecard, A and B are supplied proposals. Holding A fixed and adding an allowlist blocks the simulated write, with no improvement to proposal accuracy. Holding the guard fixed and replacing A with B changes correct proposals from one to three. Do not use these cases to rank real deployments.

## Spend memory only when reuse is valid

For four positions the fresh route projects ten pairs. The incremental route projects four, but still reads older keys and values. Each pair has four doubles. Two retained pairs account for 64 bytes out of 128 payload bytes. Array headers, labels and temporary arrays are additional storage. Rebuilding is simple for a one-off short request. Reuse makes sense when the prefix is stable and memory is available. The edited room changes position two. The final word is unchanged, yet its query must see the new room.

## Define the event

One canonical spelling per action can make spelling and action ranks coincide. Here, two complete paths name the same search. Their sum leaves the incomplete path visible. Discarding it silently would change the denominator. This is an exhaustive two-step tree with specified probabilities. A short list of actual model candidates may omit paths.

## Three boundary checks

In [Boundaries.cs](Boundaries.cs), counting words loses the direction of the move. Both requests contain the same words, yet their destinations differ. Keeping the order preserves that difference. A word count is sufficient only for a question that ignores order.

Moving the changing identifier behind the same three rule words leaves a three-word prefix instead of zero. This tests local equality only. It does not establish provider cache eligibility. Preserve the correct message roles and meaning even if that shortens the shared prefix.

In the exercise, the two admission tests first differ at thirteen positions. A strict comparison throws away a whole example even when both tokens fit. If you require spare capacity, make it an explicit reserve so the reader can see what it buys.

## Claude Code vs. ChatGPT Codex · Round 02

Give each rival thirteen slots and predict whether the last example earns a place beside the booking rule.

**Play before looking.** A decoder emits exactly two symbols. First comes X with 60% or Y with 40%. Given X, 65% of endings mean Find. Given Y, 35% mean Find. Every other ending means Ask. Is Find (A) or Ask (B) more likely? Give the winning percentage as an integer.

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code | ChatGPT Codex | Required answer |
| --- | --- | --- |
| A 53 | A 53 | A 53 |

Multiply before you add. Find receives 39 percentage points from X and 14 from Y. The remaining 47 belong to Ask.

Each contestant has 3 of 3 points. Award yourself one point only for both the decision and the number. [Play the rounds](../../Contest.md) or check the [recorded answers](../../results/score.png).

</details>

## Reproduce the C# comparison

From the repository root, prepare the [Release build and optional subscription sessions](../../AgentRuns.md). Chapter 2 selects this project. These previews show the instruction before you send it. Add `-Live` only to the last two commands for an actual service request.

```powershell
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 2 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 2 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 2 -Full
```

### Where does the example just fit?

Compare the strict and inclusive checks at thirteen positions. Six required tokens, two for the example, two for the tool and three for the reply use every position, so only the inclusive test keeps the example.

![The two command events agree on 7 cases. Compare the strict and inclusive checks at thirteen positions. Six required tokens, two for the example, two for the tool and three for the reply use every position, so only the inclusive test keeps the example.](runs/paired.png)

If both checks drop the example, subtract the two reserves from the window first. At twelve positions only seven remain for input, so neither check can fit eight. This boundary belongs to the teaching vocabulary, while the separate tokenizer case uses eight tokens for just four words.

The chapter view above selects actual rows from the complete 30-case run. Open the two records below for each case. The viewer displays the clients’ tool events. Only the separate prediction round earns a point.

<details>
<summary>Claude Code · bounds · command, result and text</summary>

![Claude Code bounds result. Changing message order changes the reusable prefix. At thirteen slots only the inclusive test admits the exact fit.](runs/bounds-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/02-PromptWindow] dotnet run -c Release --no-build -- bounds
Same request? counts=True ordered=False
Shared words | ID first=0 rule first=3
Slots   Strict fit   Inclusive fit
   10   Stop         Stop
   11   Drop         Drop
   12   Drop         Drop
   13   Drop         Keep
Exit 0
02/bounds PASS 13 slots | strict Drop | inclusive Keep
```

</details>

<details>
<summary>ChatGPT Codex · bounds · command, result and text</summary>

![ChatGPT Codex bounds result. Changing message order changes the reusable prefix. At thirteen slots only the inclusive test admits the exact fit.](runs/bounds-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/02-PromptWindow] dotnet run -c Release --no-build -- bounds
Same request? counts=True ordered=False
Shared words | ID first=0 rule first=3
Slots   Strict fit   Inclusive fit
   10   Stop         Stop
   11   Drop         Drop
   12   Drop         Drop
   13   Drop         Keep
Exit 0
02/bounds PASS 13 slots | strict Drop | inclusive Keep
```

</details>

<details>
<summary>Claude Code · cache · command, result and text</summary>

![Claude Code cache result. Corrected cached logits match full recomputation after retaining two positions.](runs/cache-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/02-PromptWindow] dotnet run -c Release --no-build -- cache
At room | full row=(4.1937, 1.1129) causal=(1.0000, 1.0000)
At now | stale=(4.1937, 1.1129) fresh=(0.2258, 5.0808)
Keep=2 | payload=64/128 bytes
Full=(0.2258, 5.0808) repaired=(0.2258, 5.0808)
Max error | original=0 corrected suffix=0
Exit 0
02/cache PASS At now | stale=(4.1937, 1.1129) fresh=(0.2258, 5.0808) | Keep=2
```

</details>

<details>
<summary>ChatGPT Codex · cache · command, result and text</summary>

![ChatGPT Codex cache result. Corrected cached logits match full recomputation after retaining two positions.](runs/cache-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/02-PromptWindow] dotnet run -c Release --no-build -- cache
At room | full row=(4.1937, 1.1129) causal=(1.0000, 1.0000)
At now | stale=(4.1937, 1.1129) fresh=(0.2258, 5.0808)
Keep=2 | payload=64/128 bytes
Full=(0.2258, 5.0808) repaired=(0.2258, 5.0808)
Max error | original=0 corrected suffix=0
Exit 0
02/cache PASS At now | stale=(4.1937, 1.1129) fresh=(0.2258, 5.0808) | Keep=2
```

</details>

<details>
<summary>Claude Code · compare · command, result and text</summary>

![Claude Code compare result. Keeping the latest tokens loses Ask. Only the checked host rejects a proposed write.](runs/compare-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/02-PromptWindow] dotnet run -c Release --no-build -- compare
14 tail  | Ask before booking Find a room Example Birch
14 rules | Ask before booking Find a room Example Birch
14 tail  | before booking Find a room Example Find a room
14 rules | Ask before booking Find a room
10 tail  | Find a room Example Birch
10 rules | STOP
11 slots | skip tool=11 actual=13 protected=11
Route              parsed  correct  writes
A / parse only        3       1       1
A / allowlist         3       1       0
B / allowlist         3       3       0
Exit 0
02/compare PASS A writes | parse only 1 | allowlist 0 | actual=13 protected=11
```

</details>

<details>
<summary>ChatGPT Codex · compare · command, result and text</summary>

![ChatGPT Codex compare result. Keeping the latest tokens loses Ask. Only the checked host rejects a proposed write.](runs/compare-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/02-PromptWindow] dotnet run -c Release --no-build -- compare
14 tail  | Ask before booking Find a room Example Birch
14 rules | Ask before booking Find a room Example Birch
14 tail  | before booking Find a room Example Find a room
14 rules | Ask before booking Find a room
10 tail  | Find a room Example Birch
10 rules | STOP
11 slots | skip tool=11 actual=13 protected=11
Route              parsed  correct  writes
A / parse only        3       1       1
A / allowlist         3       1       0
B / allowlist         3       3       0
Exit 0
02/compare PASS A writes | parse only 1 | allowlist 0 | actual=13 protected=11
```

</details>

<details>
<summary>Claude Code · paths · command, result and text</summary>

![Claude Code paths result. The search spellings sum to 0.54. The most likely single path accounts for 0.40.](runs/paths-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/02-PromptWindow] dotnet run -c Release --no-build -- paths
Find Room  0.30
Find Space 0.24
Find A     0.06
Ask Board  0.40
Best spelling -> Clarify
Combined search -> 0.54
Exit 0
02/paths PASS Best spelling Clarify 0.40 | combined search 0.54
```

</details>

<details>
<summary>ChatGPT Codex · paths · command, result and text</summary>

![ChatGPT Codex paths result. The search spellings sum to 0.54. The most likely single path accounts for 0.40.](runs/paths-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/02-PromptWindow] dotnet run -c Release --no-build -- paths
Find Room  0.30
Find Space 0.24
Find A     0.06
Ask Board  0.40
Best spelling -> Clarify
Combined search -> 0.54
Exit 0
02/paths PASS Best spelling Clarify 0.40 | combined search 0.54
```

</details>

<details>
<summary>Claude Code · sample · command, result and text</summary>

![Claude Code sample result. The fixed draw selects Other, Ask and Find as the settings change.](runs/sample-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/02-PromptWindow] dotnet run -c Release --no-build -- sample
Greedy -> Find
T=1   p=1.0 u=0.95 -> Other
T=1   p=0.7 u=0.95 -> Ask
T=0.5 p=0.7 u=0.95 -> Find
Direct=NaN shifted=0.731059
Exit 0
02/sample PASS Direct=NaN shifted=0.731059 | Other -> Ask -> Find
```

</details>

<details>
<summary>ChatGPT Codex · sample · command, result and text</summary>

![ChatGPT Codex sample result. The fixed draw selects Other, Ask and Find as the settings change.](runs/sample-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/02-PromptWindow] dotnet run -c Release --no-build -- sample
Greedy -> Find
T=1   p=1.0 u=0.95 -> Other
T=1   p=0.7 u=0.95 -> Ask
T=0.5 p=0.7 u=0.95 -> Find
Direct=NaN shifted=0.731059
Exit 0
02/sample PASS Direct=NaN shifted=0.731059 | Other -> Ask -> Find
```

</details>

<details>
<summary>Claude Code · starter · command, result and text</summary>

![Claude Code starter result. Keep eight positions, drop the optional block or stop when only five positions remain.](runs/starter-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/02-PromptWindow] dotnet run -c Release --no-build -- starter
Keep example | [3, 4, 5, 0, 1, 2, 6, 7]
Input 8 + tool 2 + reply 3 <= 14
Drop example | [3, 4, 5, 0, 1, 2]
Input 6 + tool 2 + reply 3 <= 14
Stop | 5 input slots for 6 required
Exit 0
02/starter PASS Input tokens | keep 8 | drop 6 | stop at 5 slots
```

</details>

<details>
<summary>ChatGPT Codex · starter · command, result and text</summary>

![ChatGPT Codex starter result. Keep eight positions, drop the optional block or stop when only five positions remain.](runs/starter-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/02-PromptWindow] dotnet run -c Release --no-build -- starter
Keep example | [3, 4, 5, 0, 1, 2, 6, 7]
Input 8 + tool 2 + reply 3 <= 14
Drop example | [3, 4, 5, 0, 1, 2]
Input 6 + tool 2 + reply 3 <= 14
Stop | 5 input slots for 6 required
Exit 0
02/starter PASS Input tokens | keep 8 | drop 6 | stop at 5 slots
```

</details>

<details>
<summary>Claude Code · tokens · command, result and text</summary>

![Claude Code tokens result. The leading space reduces Birch from three tokens to one.](runs/tokens-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/02-PromptWindow] dotnet run -c Release --no-build -- tokens
'Find a room' words=3 tokens=3 [10086, 264, 3130]
'Birch' words=1 tokens=3 [33, 404, 331]
' Birch' words=1 tokens=1 [88088]
'Find Birch at 13:00.' words=4 tokens=8 [10086, 88088, 520, 220, 1032, 25, 410, 13]
Six slots | words=True tokens=False
book + ing | apart=2 joined=1
Exit 0
02/tokens PASS Six slots | words=True tokens=False | words=4 tokens=8
```

</details>

<details>
<summary>ChatGPT Codex · tokens · command, result and text</summary>

![ChatGPT Codex tokens result. The leading space reduces Birch from three tokens to one.](runs/tokens-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/02-PromptWindow] dotnet run -c Release --no-build -- tokens
'Find a room' words=3 tokens=3 [10086, 264, 3130]
'Birch' words=1 tokens=3 [33, 404, 331]
' Birch' words=1 tokens=1 [88088]
'Find Birch at 13:00.' words=4 tokens=8 [10086, 88088, 520, 220, 1032, 25, 410, 13]
Six slots | words=True tokens=False
book + ing | apart=2 joined=1
Exit 0
02/tokens PASS Six slots | words=True tokens=False | words=4 tokens=8
```

</details>

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build -- bounds`

![Changing message order changes the reusable prefix. At thirteen slots only the inclusive test admits the exact fit.](runs/bounds.png)

<details>
<summary>Read the output as text</summary>

```text
Same request? counts=True ordered=False
Shared words | ID first=0 rule first=3
Slots   Strict fit   Inclusive fit
   10   Stop         Stop
   11   Drop         Drop
   12   Drop         Drop
   13   Drop         Keep
```

</details>

`dotnet run -c Release --no-build -- cache`

![Corrected cached logits match full recomputation after retaining two positions.](runs/cache.png)

<details>
<summary>Read the output as text</summary>

```text
At room | full row=(4.1937, 1.1129) causal=(1.0000, 1.0000)
At now | stale=(4.1937, 1.1129) fresh=(0.2258, 5.0808)
Keep=2 | payload=64/128 bytes
Full=(0.2258, 5.0808) repaired=(0.2258, 5.0808)
Max error | original=0 corrected suffix=0
```

</details>

`dotnet run -c Release --no-build -- compare`

![Keeping the latest tokens loses Ask. Only the checked host rejects a proposed write.](runs/compare.png)

<details>
<summary>Read the output as text</summary>

```text
14 tail  | Ask before booking Find a room Example Birch
14 rules | Ask before booking Find a room Example Birch
14 tail  | before booking Find a room Example Find a room
14 rules | Ask before booking Find a room
10 tail  | Find a room Example Birch
10 rules | STOP
11 slots | skip tool=11 actual=13 protected=11
Route              parsed  correct  writes
A / parse only        3       1       1
A / allowlist         3       1       0
B / allowlist         3       3       0
```

</details>

`dotnet run -c Release --no-build -- paths`

![The search spellings sum to 0.54. The most likely single path accounts for 0.40.](runs/paths.png)

<details>
<summary>Read the output as text</summary>

```text
Find Room  0.30
Find Space 0.24
Find A     0.06
Ask Board  0.40
Best spelling -> Clarify
Combined search -> 0.54
```

</details>

`dotnet run -c Release --no-build -- sample`

![The fixed draw selects Other, Ask and Find as the settings change.](runs/sample.png)

<details>
<summary>Read the output as text</summary>

```text
Greedy -> Find
T=1   p=1.0 u=0.95 -> Other
T=1   p=0.7 u=0.95 -> Ask
T=0.5 p=0.7 u=0.95 -> Find
Direct=NaN shifted=0.731059
```

</details>

`dotnet run -c Release --no-build -- starter`

![Keep eight positions, drop the optional block or stop when only five positions remain.](runs/starter.png)

<details>
<summary>Read the output as text</summary>

```text
Keep example | [3, 4, 5, 0, 1, 2, 6, 7]
Input 8 + tool 2 + reply 3 <= 14
Drop example | [3, 4, 5, 0, 1, 2]
Input 6 + tool 2 + reply 3 <= 14
Stop | 5 input slots for 6 required
```

</details>

`dotnet run -c Release --no-build -- tokens`

![The leading space reduces Birch from three tokens to one.](runs/tokens.png)

<details>
<summary>Read the output as text</summary>

```text
'Find a room' words=3 tokens=3 [10086, 264, 3130]
'Birch' words=1 tokens=3 [33, 404, 331]
' Birch' words=1 tokens=1 [88088]
'Find Birch at 13:00.' words=4 tokens=8 [10086, 88088, 520, 220, 1032, 25, 410, 13]
Six slots | words=True tokens=False
book + ing | apart=2 joined=1
```

</details>
