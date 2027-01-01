# Which passage survives a one-result limit?

A North employee asks about a digital board. P4 says that B17 has an electronic display. Why might a system with the right answer on file report that it found nothing?

## Claude Code vs. ChatGPT Codex · Round 09

Five passages compete for two places. Predict how far the search has to read before opening the answers.

**Play before looking.** Ranked passages are P1 hidden, P2 expired, P3 eligible, P4 hidden, P5 eligible. Take the first two then filter, or filter then take two. Is the first method empty (A yes, B no)? How deep into the original ranking must you look to find two eligible passages?

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code | ChatGPT Codex | Required answer |
| --- | --- | --- |
| A 5 | A 5 | A 5 |

The first two candidates both disappear. P3 supplies one eligible hit and only rank five supplies the second.

Each contestant has 10 of 10 points. Award yourself one point only for both the decision and the number. [Play the rounds](../../Contest.md) or check the [recorded answers](../../results/score.png).

</details>


## Reproduce the twenty comparisons

From the repository root run `pwsh -NoProfile -File Verify.ps1 -Chapter 9` to build the project and run the starter. The project is self-contained. Run `dotnet run -c Release -- all` here to repeat all twenty cases. See [setup, code and reset instructions](README.md). Each run creates new local state. Each case checks the decisions and effects it claims. Compare the evidence received with the answer returned. The timing loop prints stable checks here. [Measurements](Measurements.md) reports elapsed times separately.

The direct captures show the Windows run viewer on x64 with SDK 11.0.101, net11.0, C# 15, .NET 11.0.1 and Release binaries.

Both subscription clients ran the same Release programs. The paired Windows viewer reads their recorded tool events. The expandable captures give each client’s output and accessible text. The comparisons use fictional policies, fixed vectors and scripted decisions. Execution earns no prediction points.

![Both clients ran the ten evidence, exercise and prediction checks.](runs/paired.png)

![Both clients ran the ten graph, fusion and follow-up checks.](runs/paired-advanced.png)

## What the first result displaced

[Comparison.cs](Comparison.cs) adds one perfect match at a time. X belongs to South. Old expires today and Future begins tomorrow. All outrank P4. A late check protects the reply but loses the only usable hit. The text after the slash lists IDs scored. A trusted engine that retains all candidates could filter later and refill from the rest.

`dotnet run -c Release --no-build`

![With X, Old or Future in third position, limiting first leaves no answer. Filtering first returns P4 and scores only P4 and P8.](runs/default.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Extra    limit then filter     filter then limit
         answer / scored IDs   answer / scored IDs
-        P4/P4,P8              P4/P4,P8
X        none/P4,P8,X          P4/P4,P8
Old      none/P4,P8,Old        P4/P4,P8
Future   none/P4,P8,Future     P4/P4,P8
```

</details>

<details>
<summary>Claude Code · default · command, result and text</summary>

![Claude Code. With X, Old or Future in third position, limiting first leaves no answer. Filtering first returns P4 and scores only P4 and P8.](runs/default-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build
Extra    limit then filter     filter then limit
         answer / scored IDs   answer / scored IDs
-        P4/P4,P8              P4/P4,P8
X        none/P4,P8,X          P4/P4,P8
Old      none/P4,P8,Old        P4/P4,P8
Future   none/P4,P8,Future     P4/P4,P8
Exit 0
09/default PASS X late none/P4,P8,X | early P4/P4,P8
```

</details>

<details>
<summary>ChatGPT Codex · default · command, result and text</summary>

![ChatGPT Codex. With X, Old or Future in third position, limiting first leaves no answer. Filtering first returns P4 and scores only P4 and P8.](runs/default-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build
Extra    limit then filter     filter then limit
         answer / scored IDs   answer / scored IDs
-        P4/P4,P8              P4/P4,P8
X        none/P4,P8,X          P4/P4,P8
Old      none/P4,P8,Old        P4/P4,P8
Future   none/P4,P8,Future     P4/P4,P8
Exit 0
09/default PASS X late none/P4,P8,X | early P4/P4,P8
```

</details>

## Does the end day count?

A one-day notice begins 4 June and ends at the start of 5 June. Checking 6 June alone misses the error. The contract controls which comparison is correct. A published last valid day would call for a different rule.

`dotnet run -c Release --no-build -- dates`

![On 5 June the inclusive rule still admits the note and the exclusive rule drops it.](runs/dates.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Day          inclusive end    exclusive end
2026-06-03   False            False
2026-06-04   True             True
2026-06-05   True             False
2026-06-06   False            False
```

</details>

<details>
<summary>Claude Code · dates · command, result and text</summary>

![Claude Code. On 5 June the inclusive rule still admits the note and the exclusive rule drops it.](runs/dates-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- dates
Day          inclusive end    exclusive end
2026-06-03   False            False
2026-06-04   True             True
2026-06-05   True             False
2026-06-06   False            False
Exit 0
09/dates PASS 2026-06-05 True False
```

</details>

<details>
<summary>ChatGPT Codex · dates · command, result and text</summary>

![ChatGPT Codex. On 5 June the inclusive rule still admits the note and the exclusive rule drops it.](runs/dates-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- dates
Day          inclusive end    exclusive end
2026-06-03   False            False
2026-06-04   True             True
2026-06-05   True             False
2026-06-06   False            False
Exit 0
09/dates PASS 2026-06-05 True False
```

</details>

## When the exception is one sentence away

[Evidence.cs](Evidence.cs) keeps the passage and local sentence number together. A full paragraph costs more input, but P6.2 carries the only explicit exception. P4 never reports a pen. The split function understands this fixture alone. It cannot parse arbitrary prose or guarantee stable numbers after reordering.

`dotnet run -c Release --no-build -- chunk`

![P6.1 leaves pen support unknown. P6.1 with P6.2 explicitly rules it out.](runs/chunk.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Note       first sentence   with exception    source IDs
P4         Unknown          Unknown           P4.1
P6         Unknown          No                P6.1,P6.2
```

</details>

<details>
<summary>Claude Code · chunk · command, result and text</summary>

![Claude Code. P6.1 leaves pen support unknown. P6.1 with P6.2 explicitly rules it out.](runs/chunk-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- chunk
Note       first sentence   with exception    source IDs
P4         Unknown          Unknown           P4.1
P6         Unknown          No                P6.1,P6.2
Exit 0
09/chunk PASS P6 Unknown No P6.1,P6.2
```

</details>

<details>
<summary>ChatGPT Codex · chunk · command, result and text</summary>

![ChatGPT Codex. P6.1 leaves pen support unknown. P6.1 with P6.2 explicitly rules it out.](runs/chunk-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- chunk
Note       first sentence   with exception    source IDs
P4         Unknown          Unknown           P4.1
P6         Unknown          No                P6.1,P6.2
Exit 0
09/chunk PASS P6 Unknown No P6.1,P6.2
```

</details>

## Follow a code and a paraphrase

Both methods see exactly P4 and P8. A literal substring tolerates case but misses a synonym. Hand-assigned directions favor B17 for digital board, while the C12 direction has no score above the floor. This tests a representation, not the quality of an embedding service.

`dotnet run -c Release --no-build -- literal`

![The literal search misses digital board. The vector search misses C12. Both abstain on catering.](runs/literal.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Query            literal    cosine
B17              P4         P4
digital board    none       P4
C12              P8         none
catering         none       none
```

</details>

<details>
<summary>Claude Code · literal · command, result and text</summary>

![Claude Code. The literal search misses digital board. The vector search misses C12. Both abstain on catering.](runs/literal-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- literal
Query            literal    cosine
B17              P4         P4
digital board    none       P4
C12              P8         none
catering         none       none
Exit 0
09/literal PASS digital board none/P4 | C12 P8/none
```

</details>

<details>
<summary>ChatGPT Codex · literal · command, result and text</summary>

![ChatGPT Codex. The literal search misses digital board. The vector search misses C12. Both abstain on catering.](runs/literal-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- literal
Query            literal    cosine
B17              P4         P4
digital board    none       P4
C12              P8         none
catering         none       none
Exit 0
09/literal PASS digital board none/P4 | C12 P8/none
```

</details>

## When is the top score too low?

The best item can still be irrelevant. The floor prevents two bad returns, one for C12 and one for catering. It also leaves a real C12 question unanswered. The cutoff is specific to these invented raw cosine scores. A threshold on a differently scaled score would need its own evidence.

`dotnet run -c Release --no-build -- cutoff`

![Catering retrieves P8 without the threshold. The 0.9 floor declines it.](runs/cutoff.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Question   top score    always top   floor 0.9
B17           0.970     P4           P4
C12           0.857     P4           none
catering     -0.707     P8           none
```

</details>

<details>
<summary>Claude Code · cutoff · command, result and text</summary>

![Claude Code. Catering retrieves P8 without the threshold. The 0.9 floor declines it.](runs/cutoff-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- cutoff
Question   top score    always top   floor 0.9
B17           0.970     P4           P4
C12           0.857     P4           none
catering     -0.707     P8           none
Exit 0
09/cutoff PASS catering -0.707 P8 none
```

</details>

<details>
<summary>ChatGPT Codex · cutoff · command, result and text</summary>

![ChatGPT Codex. Catering retrieves P8 without the threshold. The 0.9 floor declines it.](runs/cutoff-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- cutoff
Question   top score    always top   floor 0.9
B17           0.970     P4           P4
C12           0.857     P4           none
catering     -0.707     P8           none
Exit 0
09/cutoff PASS catering -0.707 P8 none
```

</details>

## Which equal score wins?

[The solution](Solution.md) preserves the primary order. Only a tie invokes the effective date. Equal dates fall back to ordinal ID. A future row never becomes a candidate. Recency is a policy choice, not a universal way to resolve disagreement.

`dotnet run -c Release --no-build -- exercise`

![Recency selects P9 on a tie. The weaker P9 loses under both rules.](runs/exercise.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Same query       ID only    newest then ID
P4 alone         P4         P4
P9 first         P4         P9
P4 first         P4         P9
equal date       P4         P4
future P9        P4         P4
weaker P9        P4         P4
```

</details>

<details>
<summary>Claude Code · exercise · command, result and text</summary>

![Claude Code. Recency selects P9 on a tie. The weaker P9 loses under both rules.](runs/exercise-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- exercise
Same query       ID only    newest then ID
P4 alone         P4         P4
P9 first         P4         P9
P4 first         P4         P9
equal date       P4         P4
future P9        P4         P4
weaker P9        P4         P4
Exit 0
09/exercise PASS P9 first P4 P9 | weaker P9 P4 P4
```

</details>

<details>
<summary>ChatGPT Codex · exercise · command, result and text</summary>

![ChatGPT Codex. Recency selects P9 on a tie. The weaker P9 loses under both rules.](runs/exercise-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- exercise
Same query       ID only    newest then ID
P4 alone         P4         P4
P9 first         P4         P9
P4 first         P4         P9
equal date       P4         P4
future P9        P4         P4
weaker P9        P4         P4
Exit 0
09/exercise PASS P9 first P4 P9 | weaker P9 P4 P4
```

</details>

## What did the recipient receive?

The receiver is a local test double. It records every delivered ID before the application checks its chosen citation. With P4 first, the replies agree while the deliveries differ. With X first, the late route also loses a useful answer. No restricted content leaves this synthetic fixture.

`dotnet run -c Release --no-build -- deliver`

![Both replies cite P4 when it comes first, but only the late check sends X too.](runs/deliver.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Ranked     send then check    check then send
           received / reply   received / reply
P4         P4/P4              P4/P4
P4,X       P4,X/P4            P4/P4
X,P4       X,P4/none          P4/P4
```

</details>

<details>
<summary>Claude Code · deliver · command, result and text</summary>

![Claude Code. Both replies cite P4 when it comes first, but only the late check sends X too.](runs/deliver-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- deliver
Ranked     send then check    check then send
           received / reply   received / reply
P4         P4/P4              P4/P4
P4,X       P4,X/P4            P4/P4
X,P4       X,P4/none          P4/P4
Exit 0
09/deliver PASS P4,X P4,X/P4 P4/P4
```

</details>

<details>
<summary>ChatGPT Codex · deliver · command, result and text</summary>

![ChatGPT Codex. Both replies cite P4 when it comes first, but only the late check sends X too.](runs/deliver-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- deliver
Ranked     send then check    check then send
           received / reply   received / reply
P4         P4/P4              P4/P4
P4,X       P4,X/P4            P4/P4
X,P4       X,P4/none          P4/P4
Exit 0
09/deliver PASS P4,X P4,X/P4 P4/P4
```

</details>

## Can a real citation carry an invented claim?

The quote route checks a complete sentence from the referenced current passage. That is enough for this narrow quotation task and too strict for a writing assistant allowed to paraphrase. The wrong-room row tests whether a real but unrelated ID can launder a claim.

`dotnet run -c Release --no-build -- cite`

![The ID check accepts pen support and a paraphrase. Exact quotation rejects both.](runs/cite.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Draft       check ID           require exact quote
display     accept             accept
pen         accept             decline
other room  accept             decline
paraphrase  accept             decline
absent      decline            decline
```

</details>

<details>
<summary>Claude Code · cite · command, result and text</summary>

![Claude Code. The ID check accepts pen support and a paraphrase. Exact quotation rejects both.](runs/cite-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- cite
Draft       check ID           require exact quote
display     accept             accept
pen         accept             decline
other room  accept             decline
paraphrase  accept             decline
absent      decline            decline
Exit 0
09/cite PASS pen accept/decline | paraphrase accept/decline
```

</details>

<details>
<summary>ChatGPT Codex · cite · command, result and text</summary>

![ChatGPT Codex. The ID check accepts pen support and a paraphrase. Exact quotation rejects both.](runs/cite-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- cite
Draft       check ID           require exact quote
display     accept             accept
pen         accept             decline
other room  accept             decline
paraphrase  accept             decline
absent      decline            decline
Exit 0
09/cite PASS pen accept/decline | paraphrase accept/decline
```

</details>

## Is the search wrong or the answer wrong?

The task needs P4 for the display question. We label the proposed assertion separately. A correct passage with an unsupported sentence is an answer failure. A missing P4 is a retrieval miss even if the answer wisely declines. These four diagnostic rows are not independent quality estimates.

`dotnet run -c Release --no-build -- judge`

![P4 is a retrieval hit in both opening rows. The pen assertion is unsupported.](runs/judge.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Evidence    proposed   hit P4   ID reply   quote reply   supported
P4          display    True     accept     accept        True
P4          pen        True     accept     decline       False
P8          display    False    accept     decline       False
none        display    False    decline    decline       False
```

</details>

<details>
<summary>Claude Code · judge · command, result and text</summary>

![Claude Code. P4 is a retrieval hit in both opening rows. The pen assertion is unsupported.](runs/judge-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- judge
Evidence    proposed   hit P4   ID reply   quote reply   supported
P4          display    True     accept     accept        True
P4          pen        True     accept     decline       False
P8          display    False    accept     decline       False
none        display    False    decline    decline       False
Exit 0
09/judge PASS P4 pen | hit True ID accept quote decline support False
```

</details>

<details>
<summary>ChatGPT Codex · judge · command, result and text</summary>

![ChatGPT Codex. P4 is a retrieval hit in both opening rows. The pen assertion is unsupported.](runs/judge-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- judge
Evidence    proposed   hit P4   ID reply   quote reply   supported
P4          display    True     accept     accept        True
P4          pen        True     accept     decline       False
P8          display    False    accept     decline       False
none        display    False    decline    decline       False
Exit 0
09/judge PASS P4 pen | hit True ID accept quote decline support False
```

</details>

## Round 09 replay

These IDs are local to the frozen puzzle. Holding two output slots fixed, vary the inspected prefix. At three and four, only P3 survives. P5 finally fills the second slot. This is a proof for this ranking, not a general oversampling factor.

`dotnet run -c Release --no-build -- round`

![At depth two the first route finds nothing. Depth five recovers both eligible passages.](runs/round.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Depth   limit then filter    filter then take two
2       none                 P3,P5
3       P3                   P3,P5
4       P3                   P3,P5
5       P3,P5                P3,P5
```

</details>

<details>
<summary>Claude Code · round · command, result and text</summary>

![Claude Code. At depth two the first route finds nothing. Depth five recovers both eligible passages.](runs/round-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- round
Depth   limit then filter    filter then take two
2       none                 P3,P5
3       P3                   P3,P5
4       P3                   P3,P5
5       P3,P5                P3,P5
Exit 0
09/round PASS depth 2 none/P3,P5 | depth 5 P3,P5/P3,P5
```

</details>

<details>
<summary>ChatGPT Codex · round · command, result and text</summary>

![ChatGPT Codex. At depth two the first route finds nothing. Depth five recovers both eligible passages.](runs/round-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- round
Depth   limit then filter    filter then take two
2       none                 P3,P5
3       P3                   P3,P5
4       P3                   P3,P5
5       P3,P5                P3,P5
Exit 0
09/round PASS depth 2 none/P3,P5 | depth 5 P3,P5/P3,P5
```

</details>

## Build the exact reference in the right scope

[GraphStudy.cs](GraphStudy.cs) adds three ineligible perfect Pen matches to 256 eligible records. A full sort over permitted rows independently checks the bounded heap. Using all 259 as the reference would reward answers the caller cannot use.

`dotnet run -c Release --no-build -- exact`

![Late filtering returns seven eligible Pen records. The scoped scan returns ten.](runs/exact.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Query    filter after top 10   rank within scope
Pen       7 eligible           10
Lift     10 eligible           10
Video    10 eligible           10
Loop     10 eligible           10
Pen top 10 in scope    180 176 185 16 158 106 112 147 204 81
256 current North records out of 259. Ties use lower ID.
```

</details>

<details>
<summary>Claude Code · exact · command, result and text</summary>

![Claude Code. Late filtering returns seven eligible Pen records. The scoped scan returns ten.](runs/exact-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- exact
Query    filter after top 10   rank within scope
Pen       7 eligible           10
Lift     10 eligible           10
Video    10 eligible           10
Loop     10 eligible           10
Pen top 10 in scope    180 176 185 16 158 106 112 147 204 81
256 current North records out of 259. Ties use lower ID.
Exit 0
09/exact PASS Pen 7 vs 10 | Lift 10 vs 10
```

</details>

<details>
<summary>ChatGPT Codex · exact · command, result and text</summary>

![ChatGPT Codex. Late filtering returns seven eligible Pen records. The scoped scan returns ten.](runs/exact-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- exact
Query    filter after top 10   rank within scope
Pen       7 eligible           10
Lift     10 eligible           10
Video    10 eligible           10
Loop     10 eligible           10
Pen top 10 in scope    180 176 185 16 158 106 112 147 204 81
256 current North records out of 259. Ties use lower ID.
Exit 0
09/exact PASS Pen 7 vs 10 | Lift 10 vs 10
```

</details>

## Which links can the search follow?

Both traversals enter the bottom layer at 185. The printed pair gives the entry and the best ID at each level. Reachability explores every outgoing link and every possible descent from the top entry. Even that search misses two of the ten exact Pen neighbors. Widening a queue cannot add a missing path.

`dotnet run -c Release --no-build -- graph`

![Width ten starts and finishes the bottom layer at 185. Forty reaches 180. Neither can reach 16 or 147.](runs/graph.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Pen scan  180 176 185 16 158 106 112 147 204 81
ef=10     185 112 81 219 87 35 248 53 34 19
Path      L4 172>172 L3 172>172 L2 172>251 L1 251>185 L0 185>185
ef=40     180 176 185 158 106 112 204 81 219 87
Path      L4 172>172 L3 172>172 L2 172>251 L1 251>185 L0 185>180
Each step shows a layer, its entry ID and the best ID found.
Union of paths from L4 ID 172: 239 of 256 IDs.
Unreachable IDs in Pen top ten: 16 147
```

</details>

<details>
<summary>Claude Code · graph · command, result and text</summary>

![Claude Code. Width ten starts and finishes the bottom layer at 185. Forty reaches 180. Neither can reach 16 or 147.](runs/graph-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- graph
Pen scan  180 176 185 16 158 106 112 147 204 81
ef=10     185 112 81 219 87 35 248 53 34 19
Path      L4 172>172 L3 172>172 L2 172>251 L1 251>185 L0 185>185
ef=40     180 176 185 158 106 112 204 81 219 87
Path      L4 172>172 L3 172>172 L2 172>251 L1 251>185 L0 185>180
Each step shows a layer, its entry ID and the best ID found.
Union of paths from L4 ID 172: 239 of 256 IDs.
Unreachable IDs in Pen top ten: 16 147
Exit 0
09/graph PASS Pen best 180/185/180 | unreachable 16 147
```

</details>

<details>
<summary>ChatGPT Codex · graph · command, result and text</summary>

![ChatGPT Codex. Width ten starts and finishes the bottom layer at 185. Forty reaches 180. Neither can reach 16 or 147.](runs/graph-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- graph
Pen scan  180 176 185 16 158 106 112 147 204 81
ef=10     185 112 81 219 87 35 248 53 34 19
Path      L4 172>172 L3 172>172 L2 172>251 L1 251>185 L0 185>185
ef=40     180 176 185 158 106 112 204 81 219 87
Path      L4 172>172 L3 172>172 L2 172>251 L1 251>185 L0 185>180
Each step shows a layer, its entry ID and the best ID found.
Union of paths from L4 ID 172: 239 of 256 IDs.
Unreachable IDs in Pen top ten: 16 147
Exit 0
09/graph PASS Pen best 180/185/180 | unreachable 16 147
```

</details>

## Should the graph keep more candidates?

Only the bottom-layer search width changes between graph runs. The effort command checks every timed answer and prints invariant counts. [Measurements](Measurements.md) reports latency, method order, five launches, the serialized representation and its exclusions. The three outputs differ, which limits any claim about relative speed.

`dotnet run -c Release --no-build -- effort`

![The scan recovers 40 of 40 positions. Widths ten and forty recover 20 and 32. The graph representation takes 16,700 bytes.](runs/effort.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Search    bytes   hits/40    Pen   Lift  Video  Loop
Scan       9224      40      10     10     10    10
ef=10     16700      20       3      4      5     8
ef=40     16700      32       8      9      5    10
Per search method: 960 warmups, 9600 timed calls, all checked.
```

</details>

<details>
<summary>Claude Code · effort · command, result and text</summary>

![Claude Code. The scan recovers 40 of 40 positions. Widths ten and forty recover 20 and 32. The graph representation takes 16,700 bytes.](runs/effort-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- effort
Search    bytes   hits/40    Pen   Lift  Video  Loop
Scan       9224      40      10     10     10    10
ef=10     16700      20       3      4      5     8
ef=40     16700      32       8      9      5    10
Per search method: 960 warmups, 9600 timed calls, all checked.
Exit 0
09/effort PASS hits 40/20/32 of 40 | bytes 9224 vs 16700
```

</details>

<details>
<summary>ChatGPT Codex · effort · command, result and text</summary>

![ChatGPT Codex. The scan recovers 40 of 40 positions. Widths ten and forty recover 20 and 32. The graph representation takes 16,700 bytes.](runs/effort-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- effort
Search    bytes   hits/40    Pen   Lift  Video  Loop
Scan       9224      40      10     10     10    10
ef=10     16700      20       3      4      5     8
ef=40     16700      32       8      9      5    10
Per search method: 960 warmups, 9600 timed calls, all checked.
Exit 0
09/effort PASS hits 40/20/32 of 40 | bytes 9224 vs 16700
```

</details>

## Do better neighbors give a better answer?

A topic comes from the policy metadata assigned before its coordinates. It is a separate label from the neighbor set, though the generator biases the coordinates toward the topic. Four constructed queries cannot replace independent human judgments on representative tasks.

`dotnet run -c Release --no-build -- relevance`

![Video retrieves five of the exact ten at both widths. The count of Video policies falls from eight to seven.](runs/relevance.png)

<details>
<summary>Direct execution and transcript</summary>

```text
         exact hits / 10        topic hits / 10
Query    ef10   ef40            scan   ef10   ef40
Pen        3      8               5      2      4
Lift       4      9               8      6      8
Video      5      5               9      8      7
Loop       8     10               9      8      9
A topic hit has the requested feature in the policy record.
```

</details>

<details>
<summary>Claude Code · relevance · command, result and text</summary>

![Claude Code. Video retrieves five of the exact ten at both widths. The count of Video policies falls from eight to seven.](runs/relevance-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- relevance
         exact hits / 10        topic hits / 10
Query    ef10   ef40            scan   ef10   ef40
Pen        3      8               5      2      4
Lift       4      9               8      6      8
Video      5      5               9      8      7
Loop       8     10               9      8      9
A topic hit has the requested feature in the policy record.
Exit 0
09/relevance PASS Video recall 5/5 | topic 8/7
```

</details>

<details>
<summary>ChatGPT Codex · relevance · command, result and text</summary>

![ChatGPT Codex. Video retrieves five of the exact ten at both widths. The count of Video policies falls from eight to seven.](runs/relevance-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- relevance
         exact hits / 10        topic hits / 10
Query    ef10   ef40            scan   ef10   ef40
Pen        3      8               5      2      4
Lift       4      9               8      6      8
Video      5      5               9      8      7
Loop       8     10               9      8      9
A topic hit has the requested feature in the policy record.
Exit 0
09/relevance PASS Video recall 5/5 | topic 8/7
```

</details>

## Who wins when the first choices disagree?

[Fusion.cs](Fusion.cs) uses 1/(60 + rank) with one-based ranks. A second-place vote twice beats one first-place vote. With no overlap the identifier breaks the tie. Agreement cannot manufacture permission or verify pen support.

`dotnet run -c Release --no-build -- fusion`

![P4 finishes second twice and wins the combined list with 0.032258.](runs/fusion.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Lists           lexical   vector   fused    winning score
agree           P4        P4       P4       0.032787
overlap         P8        T1       P4       0.032258
disjoint        P8        P4       P4       0.016393
lexical only    T1        -        T1       0.016393
```

</details>

<details>
<summary>Claude Code · fusion · command, result and text</summary>

![Claude Code. P4 finishes second twice and wins the combined list with 0.032258.](runs/fusion-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- fusion
Lists           lexical   vector   fused    winning score
agree           P4        P4       P4       0.032787
overlap         P8        T1       P4       0.032258
disjoint        P8        P4       P4       0.016393
lexical only    T1        -        T1       0.016393
Exit 0
09/fusion PASS overlap P8 + T1 -> P4 0.032258
```

</details>

<details>
<summary>ChatGPT Codex · fusion · command, result and text</summary>

![ChatGPT Codex. P4 finishes second twice and wins the combined list with 0.032258.](runs/fusion-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- fusion
Lists           lexical   vector   fused    winning score
agree           P4        P4       P4       0.032787
overlap         P8        T1       P4       0.032258
disjoint        P8        P4       P4       0.016393
lexical only    T1        -        T1       0.016393
Exit 0
09/fusion PASS overlap P8 + T1 -> P4 0.032258
```

</details>

## Should the same list vote twice?

Dropping the duplicate before assigning ranks also repairs P4’s position. The clean score for P4 is 1/62 + 1/61 in both rows. Repeating an ID inside one list differs from finding it independently in a second list.

`dotnet run -c Release --no-build -- duplicate`

![Repeated P8 wins without duplicate handling. One vote per list restores P4.](runs/duplicate.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Lexical    vector   count repeated IDs    one vote per list
P8,P4      P4       P4 0.032522           P4 0.032522
P8,P8,P4   P4       P8 0.032522           P4 0.032522
```

</details>

<details>
<summary>Claude Code · duplicate · command, result and text</summary>

![Claude Code. Repeated P8 wins without duplicate handling. One vote per list restores P4.](runs/duplicate-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- duplicate
Lexical    vector   count repeated IDs    one vote per list
P8,P4      P4       P4 0.032522           P4 0.032522
P8,P8,P4   P4       P8 0.032522           P4 0.032522
Exit 0
09/duplicate PASS P8,P8,P4 P4 P8 0.032522 P4 0.032522
```

</details>

<details>
<summary>ChatGPT Codex · duplicate · command, result and text</summary>

![ChatGPT Codex. Repeated P8 wins without duplicate handling. One vote per list restores P4.](runs/duplicate-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- duplicate
Lexical    vector   count repeated IDs    one vote per list
P8,P4      P4       P4 0.032522           P4 0.032522
P8,P8,P4   P4       P8 0.032522           P4 0.032522
Exit 0
09/duplicate PASS P8,P8,P4 P4 P8 0.032522 P4 0.032522
```

</details>

## Can the second stage recover a missing test?

The fixture orders by relevance to the room and requested fact inside the fused prefix. Width one leaves only a display report. Width two allows T1 to move up. Tested reports the existence of a test. The test result still determines what to say.

`dotnet run -c Release --no-build -- rerank`

![Only a two-item window exposes the pen test T1 to the reranker.](runs/rerank.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Need       window    fused top    reranked   verified answer
display    2         P4           P4         display
pen        1         P4           P4         decline
pen        2         P4           T1         tested
```

</details>

<details>
<summary>Claude Code · rerank · command, result and text</summary>

![Claude Code. Only a two-item window exposes the pen test T1 to the reranker.](runs/rerank-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- rerank
Need       window    fused top    reranked   verified answer
display    2         P4           P4         display
pen        1         P4           P4         decline
pen        2         P4           T1         tested
Exit 0
09/rerank PASS pen width 1 decline | width 2 T1 tested
```

</details>

<details>
<summary>ChatGPT Codex · rerank · command, result and text</summary>

![ChatGPT Codex. Only a two-item window exposes the pen test T1 to the reranker.](runs/rerank-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- rerank
Need       window    fused top    reranked   verified answer
display    2         P4           P4         display
pen        1         P4           P4         decline
pen        2         P4           T1         tested
Exit 0
09/rerank PASS pen width 1 decline | width 2 T1 tested
```

</details>

## What should the second read ask?

[FollowUp.cs](FollowUp.cs) uses fixed source order and excludes already returned records. The display needs one read. When pen evidence is absent the narrower route still spends a read and declines. Count attempted searches even when no record comes back.

`dotnet run -c Release --no-build -- narrow`

![The broad read finds U1 and declines. The targeted test finds T1 and answers Yes or No.](runs/narrow.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Question      next room hit         target test
Display       Yes P4 1              Yes P4 1
Pen works     Decline P4+U1 2       Yes P4+T1 2
Pen fails     Decline P4+U1 2       No P4+T1 2
No test       Decline P4+U1 2       Decline P4 2
```

</details>

<details>
<summary>Claude Code · narrow · command, result and text</summary>

![Claude Code. The broad read finds U1 and declines. The targeted test finds T1 and answers Yes or No.](runs/narrow-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- narrow
Question      next room hit         target test
Display       Yes P4 1              Yes P4 1
Pen works     Decline P4+U1 2       Yes P4+T1 2
Pen fails     Decline P4+U1 2       No P4+T1 2
No test       Decline P4+U1 2       Decline P4 2
Exit 0
09/narrow PASS Pen works Decline P4+U1 vs Yes P4+T1
```

</details>

<details>
<summary>ChatGPT Codex · narrow · command, result and text</summary>

![ChatGPT Codex. The broad read finds U1 and declines. The targeted test finds T1 and answers Yes or No.](runs/narrow-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- narrow
Question      next room hit         target test
Display       Yes P4 1              Yes P4 1
Pen works     Decline P4+U1 2       Yes P4+T1 2
Pen fails     Decline P4+U1 2       No P4+T1 2
No test       Decline P4+U1 2       Decline P4 2
Exit 0
09/narrow PASS Pen works Decline P4+U1 vs Yes P4+T1
```

</details>

## What if another source contradicts the test?

The third query checks service state only after a positive pen result. Repeating a test can echo the same evidence. Disagreement produces Review. An absent bulletin leaves the positive test in force. A failed test ends the run without challenging the negative.

`dotnet run -c Release --no-build -- contradict`

![With an outage, T2 reinforces Yes. A service bulletin changes the result to Review.](runs/contradict.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Pen           repeat test           service check
Working       Yes P4+T1+T2 3        Yes P4+T1+S1 3
Outage        Yes P4+T1+T2 3        Review P4+T1+S1 3
No bulletin   Yes P4+T1+T2 3        Yes P4+T1 3
Failed test   No P4+T1 2            No P4+T1 2
```

</details>

<details>
<summary>Claude Code · contradict · command, result and text</summary>

![Claude Code. With an outage, T2 reinforces Yes. A service bulletin changes the result to Review.](runs/contradict-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- contradict
Pen           repeat test           service check
Working       Yes P4+T1+T2 3        Yes P4+T1+S1 3
Outage        Yes P4+T1+T2 3        Review P4+T1+S1 3
No bulletin   Yes P4+T1+T2 3        Yes P4+T1 3
Failed test   No P4+T1 2            No P4+T1 2
Exit 0
09/contradict PASS Outage Yes P4+T1+T2 vs Review P4+T1+S1
```

</details>

<details>
<summary>ChatGPT Codex · contradict · command, result and text</summary>

![ChatGPT Codex. With an outage, T2 reinforces Yes. A service bulletin changes the result to Review.](runs/contradict-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- contradict
Pen           repeat test           service check
Working       Yes P4+T1+T2 3        Yes P4+T1+S1 3
Outage        Yes P4+T1+T2 3        Review P4+T1+S1 3
No bulletin   Yes P4+T1+T2 3        Yes P4+T1 3
Failed test   No P4+T1 2            No P4+T1 2
Exit 0
09/contradict PASS Outage Yes P4+T1+T2 vs Review P4+T1+S1
```

</details>

## Locate the first different search

The Working and Outage files differ in one service fact. Fixed three-read budgets make the branches comparable. These structured local results show a routing decision and a stop rule. They establish no autonomous model success rate.

`dotnet run -c Release --no-build -- trace`

![Both traces read Room and Test. Only the last query changes. The outage yields Yes versus Review.](runs/trace.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Case/read  repeat test            service check
Working 1  Room/P4                Room/P4
Working 2  Test/T1                Test/T1
Working 3  Test/T2                Service/S1
Result     Yes P4+T1+T2 3         Yes P4+T1+S1 3
Outage  1  Room/P4                Room/P4
Outage  2  Test/T1                Test/T1
Outage  3  Test/T2                Service/S1
Result     Yes P4+T1+T2 3         Review P4+T1+S1 3
```

</details>

<details>
<summary>Claude Code · trace · command, result and text</summary>

![Claude Code. Both traces read Room and Test. Only the last query changes. The outage yields Yes versus Review.](runs/trace-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- trace
Case/read  repeat test            service check
Working 1  Room/P4                Room/P4
Working 2  Test/T1                Test/T1
Working 3  Test/T2                Service/S1
Result     Yes P4+T1+T2 3         Yes P4+T1+S1 3
Outage  1  Room/P4                Room/P4
Outage  2  Test/T1                Test/T1
Outage  3  Test/T2                Service/S1
Result     Yes P4+T1+T2 3         Review P4+T1+S1 3
Exit 0
09/trace PASS third read Test/T2 vs Service/S1 | Yes vs Review
```

</details>

<details>
<summary>ChatGPT Codex · trace · command, result and text</summary>

![ChatGPT Codex. Both traces read Room and Test. Only the last query changes. The outage yields Yes versus Review.](runs/trace-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
[chapters/09-PolicySearch] dotnet run -c Release --no-build -- trace
Case/read  repeat test            service check
Working 1  Room/P4                Room/P4
Working 2  Test/T1                Test/T1
Working 3  Test/T2                Service/S1
Result     Yes P4+T1+T2 3         Yes P4+T1+S1 3
Outage  1  Room/P4                Room/P4
Outage  2  Test/T1                Test/T1
Outage  3  Test/T2                Service/S1
Result     Yes P4+T1+T2 3         Review P4+T1+S1 3
Exit 0
09/trace PASS third read Test/T2 vs Service/S1 | Yes vs Review
```

</details>
