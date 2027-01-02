# Chapter 2. Where does the first difference appear?

[Chapter 2 project](README.md) · [Worked solution](Solution.md) · [Scoring rules](../../Contest.md)

## Claude Code vs. ChatGPT Codex · Round 02

Write down how many of 100 starts reach Find through each first symbol. The probabilities in this round differ from the `paths` experiment.

**Play before looking.** A decoder emits exactly two symbols. First comes X with 60% or Y with 40%. Given X, 65% of endings mean Find. Given Y, 35% mean Find. Every other ending means Ask. Is Find (A) or Ask (B) more likely? Give the winning percentage as an integer.

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code ‒ Opus 5.6 | ChatGPT Codex ‒ GPT-6.3 Astra | Required answer |
| --- | --- | --- |
| A 53 | A 53 | A 53 |

Multiply before you add. Find receives 39 percentage points from X and 14 from Y. The remaining 47 belong to Ask.

Claude Code has 3 of 3 points. ChatGPT Codex has 3 of 3 points. Keep a separate score for yourself. Award yourself one point only if both the decision and the number match. The [contest rules and recorded sheets](../../Contest.md) explain how to check your answers.

</details>

## Trace the seven local cases

From this project directory run `dotnet run -c Release`. To isolate a pair, append `--` followed by the mode in the table. Rerun to reset. Each mode creates its own synthetic data and fails on a changed result.

| Mode | Simpler choice | Alternative | First difference |
| --- | --- | --- | --- |
| [tokens](Tokens.cs) | Count words | Encode the final text | Four words need eight tokens. Six positions are insufficient. |
| [starter](Prompt.cs) and [compare](Comparison.cs) | Keep recent positions | Keep required blocks | With ten words for nine input slots, the tail loses “Ask.” |
| [compare](Comparison.cs) | Reserve only the reply | Reserve the result too | The 11-position estimate grows to 13 when the tool result arrives. |
| [sample](Sampling.cs) | Exponentiate directly | Subtract the maximum | Infinity divided by infinity becomes NaN. The shifted result is finite. |
| [sample](Sampling.cs) | Draw from all candidates | Restrict cumulative mass, then change temperature | The same draw selects Other, then Ask, then Find. |
| [compare](Comparison.cs) | Count valid strings | Check task and independent permission | Three parseable replies can conceal two errors and one prohibited dispatch. |
| [cache](Decoder.cs) | Read the full training row | Hide later positions | Including the future breaks the tie at room. |
| [cache](Decoder.cs) | Recompute each prefix | Retain unchanged pairs | Every checked logit agrees within 1e-12. Retaining stale pairs flips the preferred room. |
| [paths](Paths.cs) | Rank a spelling | Sum disjoint paths by action | The largest path has 0.40, but the two search paths carry 0.54. |
| [bounds](Boundaries.cs) | Require spare space | Allow an exact fit | The two admission tests differ at 13 positions. |

## Match the unit to the decision

Word counts work on the first short request and fail as soon as the vocabulary splits a name and a time. The model encoding and message envelope determine admission. A local tokenizer costs a vocabulary load and cannot discover hidden provider overhead. The tiny encoding intentionally makes each lost position visible. Keeping the latest words works for disposable history. Required instructions and tool exchanges need explicit boundaries.

## Separate model behavior from host behavior

The sampler demonstrates the mechanics of a fixed draw. A smaller nucleus discards options and a lower temperature concentrates weight on the leader. Neither checks evidence. In the separate scorecard, A and B are supplied proposals. Holding A fixed and adding an allowlist blocks the simulated write, with no improvement to proposal accuracy. Holding the guard fixed and replacing A with B changes correct proposals from one to three. Do not use these cases to rank real deployments.

## Spend memory only when reuse is valid

For four positions the fresh route projects ten pairs. The incremental route projects four, but still reads older keys and values. Each pair has four doubles. Two retained pairs account for 64 bytes out of 128 payload bytes. Array headers, labels and temporary arrays are additional storage. Rebuilding is simple for a one-off short request. Reuse makes sense when the prefix is stable and memory is available. The edited room changes position two. The final word is unchanged, yet its query must see the new room.

## Define the event

One canonical spelling per action can make spelling and action ranks coincide. Here, two complete paths name the same search. In the [recorded paths](runs/paths.txt), `Find Room` and `Find Space` carry 0.30 and 0.24. Out of 100 starts in those proportions, 54 reach Search and six stop at `Find A`. A log of completed replies would show 54 searches among 94 replies, about 57.4%. For this tree, the fraction of arrivals that reach Search is 54%. This is an exhaustive two-step tree with specified probabilities. A short list of actual model candidates may omit paths.

## Three boundary checks

In [Boundaries.cs](Boundaries.cs), counting words loses the direction of the move. Both requests contain the same words, yet their destinations differ. Keeping the order preserves that difference. A word count is sufficient only for a question that ignores order.

Moving the changing identifier behind the same three rule words leaves a three-word prefix instead of zero. This tests local equality only. It does not establish provider cache eligibility. Preserve the correct message roles and meaning even if that shortens the shared prefix.

In the exercise, the two admission tests first differ at thirteen positions. A strict comparison throws away a whole example even when both tokens fit. If you require spare capacity, make it an explicit reserve so the reader can see what it buys.

## Reproduce the C# comparison

Use PowerShell 7.3 or later at the repository root. The first command prepares the Release build and runs the starter. The second runs the comparisons locally. The last two preview the separate subscription requests. Review [the setup and limits](../../AgentRuns.md) before adding `-Live` to either preview.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 2
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 2 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 2 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 2 -Full
```

The [tested project](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/d5d04c0f9747ceef63d06aef2acead2dfcf3d993/chapters/02-PromptWindow) ran on Windows x64 with SDK 11.0.101, net11.0, .NET 11.0.1 and C# 15. Run individual commands in this project folder. Start a new process to reset the fixture.

### What the two clients ran

[Model identifiers and limits](../../AgentRuns.md#what-the-model-labels-establish) · [All comparisons](../../Comparisons.md)

Claude Code ‒ Opus 5.6 (client 2.1.335) and ChatGPT Codex ‒ GPT-6.3 Astra (client 0.180.0-alpha.5.1) each ran the same chapter command. We explicitly selected `high` effort in both clients. The shared label cannot establish equal reasoning budgets. The application uses local test data. A successful run earns no prediction points.

The Windows viewer shows recorded command events. Paired views select one result per case. The direct and client captures below include the full case output. A pass means the program reproduced the expected behavior, including deliberate failures. If a result differs, compare the command and exit status first, then find the first output line that diverges.

### Where does the example just fit?

Compare the strict and inclusive checks at thirteen positions. Six required tokens, two for the example, two for the tool and three for the reply use every position, so only the inclusive test keeps the example.

![Compare the strict and inclusive checks at thirteen positions. Six required tokens, two for the example, two for the tool and three for the reply use every position, so only the inclusive test keeps the example.](runs/paired.png)

*Both clients · comparison results* · [Read both client results as text](runs/paired.txt)

If both checks drop the example, subtract the two reserves from the window first. At twelve positions only seven remain for input, so neither check can fit eight. This boundary belongs to the teaching vocabulary, while the separate tokenizer case uses eight tokens for just four words.

## Captured runs

### `bounds`

`dotnet run -c Release --no-build -- bounds`

![Changing message order changes the reusable prefix. At thirteen slots only the inclusive test admits the exact fit.](runs/bounds.png)

*Direct run · bounds · exit 0* · [Command and result](runs/bounds.txt)

<details>
<summary>Direct execution and transcript</summary>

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

<details>
<summary>Claude Code ‒ Opus 5.6 · bounds · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Changing message order changes the reusable prefix. At thirteen slots only the inclusive test admits the exact fit.](runs/bounds-claude.png)

*Claude Code ‒ Opus 5.6 · bounds · exit 0* · [Command and result](runs/bounds-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 2 -Full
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
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · bounds · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Changing message order changes the reusable prefix. At thirteen slots only the inclusive test admits the exact fit.](runs/bounds-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · bounds · exit 0* · [Command and result](runs/bounds-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 2 -Full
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

### `cache`

`dotnet run -c Release --no-build -- cache`

![Corrected cached logits match full recomputation after retaining two positions.](runs/cache.png)

*Direct run · cache · exit 0* · [Command and result](runs/cache.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
At room | full row=(4.1937, 1.1129) causal=(1.0000, 1.0000)
At now | stale=(4.1937, 1.1129) fresh=(0.2258, 5.0808)
Keep=2 | payload=64/128 bytes
Full=(0.2258, 5.0808) repaired=(0.2258, 5.0808)
Max error | original=0 corrected suffix=0
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · cache · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Corrected cached logits match full recomputation after retaining two positions.](runs/cache-claude.png)

*Claude Code ‒ Opus 5.6 · cache · exit 0* · [Command and result](runs/cache-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 2 -Full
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
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · cache · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Corrected cached logits match full recomputation after retaining two positions.](runs/cache-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · cache · exit 0* · [Command and result](runs/cache-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 2 -Full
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

### `compare`

`dotnet run -c Release --no-build -- compare`

![Keeping the latest tokens loses Ask. Only the checked host rejects a proposed write.](runs/compare.png)

*Direct run · compare · exit 0* · [Command and result](runs/compare.txt)

<details>
<summary>Direct execution and transcript</summary>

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

<details>
<summary>Claude Code ‒ Opus 5.6 · compare · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Keeping the latest tokens loses Ask. Only the checked host rejects a proposed write.](runs/compare-claude.png)

*Claude Code ‒ Opus 5.6 · compare · exit 0* · [Command and result](runs/compare-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 2 -Full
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
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · compare · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Keeping the latest tokens loses Ask. Only the checked host rejects a proposed write.](runs/compare-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · compare · exit 0* · [Command and result](runs/compare-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 2 -Full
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

### `paths`

`dotnet run -c Release --no-build -- paths`

![The search spellings sum to 0.54. The most likely single path accounts for 0.40.](runs/paths.png)

*Direct run · paths · exit 0* · [Command and result](runs/paths.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Find Room  0.30
Find Space 0.24
Find A     0.06
Ask Board  0.40
Best spelling -> Clarify
Combined search -> 0.54
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · paths · command, result and text</summary>

![Claude Code ‒ Opus 5.6. The search spellings sum to 0.54. The most likely single path accounts for 0.40.](runs/paths-claude.png)

*Claude Code ‒ Opus 5.6 · paths · exit 0* · [Command and result](runs/paths-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 2 -Full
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
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · paths · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. The search spellings sum to 0.54. The most likely single path accounts for 0.40.](runs/paths-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · paths · exit 0* · [Command and result](runs/paths-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 2 -Full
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

### `sample`

`dotnet run -c Release --no-build -- sample`

![The fixed draw selects Other, Ask and Find as the settings change.](runs/sample.png)

*Direct run · sample · exit 0* · [Command and result](runs/sample.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Greedy -> Find
T=1   p=1.0 u=0.95 -> Other
T=1   p=0.7 u=0.95 -> Ask
T=0.5 p=0.7 u=0.95 -> Find
Direct=NaN shifted=0.731059
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · sample · command, result and text</summary>

![Claude Code ‒ Opus 5.6. The fixed draw selects Other, Ask and Find as the settings change.](runs/sample-claude.png)

*Claude Code ‒ Opus 5.6 · sample · exit 0* · [Command and result](runs/sample-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 2 -Full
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
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · sample · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. The fixed draw selects Other, Ask and Find as the settings change.](runs/sample-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · sample · exit 0* · [Command and result](runs/sample-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 2 -Full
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

### `starter`

`dotnet run -c Release --no-build -- starter`

![Keep eight positions, drop the optional block or stop when only five positions remain.](runs/starter.png)

*Direct run · starter · exit 0* · [Command and result](runs/starter.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Keep example | [3, 4, 5, 0, 1, 2, 6, 7]
Input 8 + tool 2 + reply 3 <= 14
Drop example | [3, 4, 5, 0, 1, 2]
Input 6 + tool 2 + reply 3 <= 14
Stop | 5 input slots for 6 required
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · starter · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Keep eight positions, drop the optional block or stop when only five positions remain.](runs/starter-claude.png)

*Claude Code ‒ Opus 5.6 · starter · exit 0* · [Command and result](runs/starter-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 2 -Full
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
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · starter · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Keep eight positions, drop the optional block or stop when only five positions remain.](runs/starter-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · starter · exit 0* · [Command and result](runs/starter-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 2 -Full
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

### `tokens`

`dotnet run -c Release --no-build -- tokens`

![The leading space reduces Birch from three tokens to one.](runs/tokens.png)

*Direct run · tokens · exit 0* · [Command and result](runs/tokens.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
'Find a room' words=3 tokens=3 [10086, 264, 3130]
'Birch' words=1 tokens=3 [33, 404, 331]
' Birch' words=1 tokens=1 [88088]
'Find Birch at 13:00.' words=4 tokens=8 [10086, 88088, 520, 220, 1032, 25, 410, 13]
Six slots | words=True tokens=False
book + ing | apart=2 joined=1
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · tokens · command, result and text</summary>

![Claude Code ‒ Opus 5.6. The leading space reduces Birch from three tokens to one.](runs/tokens-claude.png)

*Claude Code ‒ Opus 5.6 · tokens · exit 0* · [Command and result](runs/tokens-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 2 -Full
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
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · tokens · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. The leading space reduces Birch from three tokens to one.](runs/tokens-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · tokens · exit 0* · [Command and result](runs/tokens-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 2 -Full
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

[Play Round 03](../03-RequestReader/Comparison.md) · [Back to the project](README.md)
