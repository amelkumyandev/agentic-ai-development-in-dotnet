# What does a saved preference still establish?

Alex saved Digital for future meetings, then asked for Whiteboard for one meeting. A file survives a restart. Which board should a new run use?

## Claude Code vs. ChatGPT Codex · Round 11

Keep Alex’s file exactly as it was yesterday and predict which preference still applies today.

**Play before looking.** Intervals include the start and exclude the end. Alex has a preference valid on days [2,9), recorded day 4. A correction recorded day 8 shortens validity to [2,6). Use the latest record known by the query day, inclusive. On day 7 would the system then have applied it for day 7 (A yes, B no)? As known on day 8, how many whole days does the corrected interval cover in total?

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code | ChatGPT Codex | Required answer |
| --- | --- | --- |
| A 4 | A 4 | A 4 |

The correction had not arrived on day 7. After it arrives, the covered days are 2, 3, 4 and 5.

Each contestant has 12 of 12 points. Award yourself one point only for both the decision and the number. [Play the rounds](../../Contest.md) or check the [recorded answers](../../results/score.png).

</details>


## Reproduce the twenty comparisons

From the repository root run `pwsh -NoProfile -File Verify.ps1 -Chapter 11` to build the project and run the starter. The project is self-contained. Run `dotnet run -c Release -- all` here to repeat all twenty cases. See [setup, code and reset instructions](README.md). Each run creates new local state. Each case checks the decisions and effects it claims. The full run requires Windows and SQL Server Express LocalDB. Use `dotnet run -c Release -- portable` to run the nineteen cases that need no database. Both the portable and full runs include a child process.

The direct captures show the Windows run viewer on x64 with SDK 11.0.101, net11.0, C# 15, .NET 11.0.1 and Release binaries.

Both subscription clients ran the same Release programs. The paired Windows viewer reads their recorded tool events. The expandable captures give each client’s output and accessible text. The comparisons use synthetic records, a local receiver and scripted decisions. Execution earns no prediction points.

![Both clients ran the ten preference, session and prediction checks.](runs/paired.png)

![Both clients ran the ten temporal, propagation and support checks.](runs/paired-advanced.png)

## When today’s choice leaks into tomorrow

[Comparison.cs](Comparison.cs) starts from the same saved Digital preference twice. Both selectors apply the one-time request today. On the next meeting one repeats the result and the other consults the standing instruction. Reuse of the last result is appropriate only for an explicit repeat of that choice.

`dotnet run -c Release --no-build`

![Digital survives a normal meeting. A one-meeting Whiteboard choice changes tomorrow only if the host reuses the last selection.](runs/default.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Today        last choice tomorrow   saved tomorrow
Digital      Digital                Digital
Whiteboard   Whiteboard             Digital
```

</details>

<details>
<summary>Claude Code · default · command, result and text</summary>

![Claude Code. Digital survives a normal meeting. A one-meeting Whiteboard choice changes tomorrow only if the host reuses the last selection.](runs/default-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build
Today        last choice tomorrow   saved tomorrow
Digital      Digital                Digital
Whiteboard   Whiteboard             Digital
Exit 0
11/default PASS M7 Whiteboard | next Whiteboard/Digital
```

</details>

<details>
<summary>ChatGPT Codex · default · command, result and text</summary>

![ChatGPT Codex. Digital survives a normal meeting. A one-meeting Whiteboard choice changes tomorrow only if the host reuses the last selection.](runs/default-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build
Today        last choice tomorrow   saved tomorrow
Digital      Digital                Digital
Whiteboard   Whiteboard             Digital
Exit 0
11/default PASS M7 Whiteboard | next Whiteboard/Digital
```

</details>

## Permission to remember

Compare the last two rows. Only permission to update the standing preference changes. Separate write lists distinguish leaving the old choice untouched from saving another copy. This example takes the permission decision from its caller. It makes no claim about how the caller obtained it.

`dotnet run -c Release --no-build -- consent`

![Without consent the automatic path writes Whiteboard even over an existing Digital choice. The gated path records no write. With consent both record one write.](runs/consent.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Saved     opt in   auto-save   explicit   writes
none      False    Whiteboard  none       1/0
Digital   False    Whiteboard  Digital    1/0
Digital   True     Whiteboard  Whiteboard 1/1
```

</details>

<details>
<summary>Claude Code · consent · command, result and text</summary>

![Claude Code. Without consent the automatic path writes Whiteboard even over an existing Digital choice. The gated path records no write. With consent both record one write.](runs/consent-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- consent
Saved     opt in   auto-save   explicit   writes
none      False    Whiteboard  none       1/0
Digital   False    Whiteboard  Digital    1/0
Digital   True     Whiteboard  Whiteboard 1/1
Exit 0
11/consent PASS no grant 1/0 | grant 1/1
```

</details>

<details>
<summary>ChatGPT Codex · consent · command, result and text</summary>

![ChatGPT Codex. Without consent the automatic path writes Whiteboard even over an existing Digital choice. The gated path records no write. With consent both record one write.](runs/consent-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- consent
Saved     opt in   auto-save   explicit   writes
none      False    Whiteboard  none       1/0
Digital   False    Whiteboard  Digital    1/0
Digital   True     Whiteboard  Whiteboard 1/1
Exit 0
11/consent PASS no grant 1/0 | grant 1/1
```

</details>

## Which meeting owns the exception?

The first path selects the last choice for that account in this ordered array. The second checks which meeting the instruction covers. Both agree on M7. Equal meeting identifiers across different accounts do not share a preference.

`dotnet run -c Release --no-build -- scope`

![Alex receives Whiteboard for M7 and Digital for M8 with scope checks. Sam receives neither.](runs/scope.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Account  meeting  last for owner   scoped
Alex     M7       Whiteboard       Whiteboard
Alex     M8       Whiteboard       Digital
Sam      M7       none             none
```

</details>

<details>
<summary>Claude Code · scope · command, result and text</summary>

![Claude Code. Alex receives Whiteboard for M7 and Digital for M8 with scope checks. Sam receives neither.](runs/scope-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- scope
Account  meeting  last for owner   scoped
Alex     M7       Whiteboard       Whiteboard
Alex     M8       Whiteboard       Digital
Sam      M7       none             none
Exit 0
11/scope PASS M8 Whiteboard | Digital
```

</details>

<details>
<summary>ChatGPT Codex · scope · command, result and text</summary>

![ChatGPT Codex. Alex receives Whiteboard for M7 and Digital for M8 with scope checks. Sam receives neither.](runs/scope-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- scope
Account  meeting  last for owner   scoped
Alex     M7       Whiteboard       Whiteboard
Alex     M8       Whiteboard       Digital
Sam      M7       none             none
Exit 0
11/scope PASS M8 Whiteboard | Digital
```

</details>

## When a newer fact loses

This host trusts the organizer to choose a board, uses meeting-specific instructions ahead of defaults and compares source sequence inside a scope. Merely picking the greatest sequence works for competing edits in a single trusted scope. The claims assume a unique host order and one task owner.

`dotnet run -c Release --no-build -- precedence`

![A later saved Chalk default leaves the M7 Whiteboard exception intact. A directory note cannot override Digital. A newer M7 edit wins even when delivered first.](runs/precedence.png)

<details>
<summary>Direct execution and transcript</summary>

```text
M7          newest       scoped
ordinary    Whiteboard   Whiteboard
new default Chalk        Whiteboard
room note   Screen       Digital
edit first  Paper        Paper
```

</details>

<details>
<summary>Claude Code · precedence · command, result and text</summary>

![Claude Code. A later saved Chalk default leaves the M7 Whiteboard exception intact. A directory note cannot override Digital. A newer M7 edit wins even when delivered first.](runs/precedence-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- precedence
M7          newest       scoped
ordinary    Whiteboard   Whiteboard
new default Chalk        Whiteboard
room note   Screen       Digital
edit first  Paper        Paper
Exit 0
11/precedence PASS note Screen/Digital | edit Paper
```

</details>

<details>
<summary>ChatGPT Codex · precedence · command, result and text</summary>

![ChatGPT Codex. A later saved Chalk default leaves the M7 Whiteboard exception intact. A directory note cannot override Digital. A newer M7 edit wins even when delivered first.](runs/precedence-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- precedence
M7          newest       scoped
ordinary    Whiteboard   Whiteboard
new default Chalk        Whiteboard
room note   Screen       Digital
edit first  Paper        Paper
Exit 0
11/precedence PASS note Screen/Digital | edit Paper
```

</details>

## What survives a fresh process?

[Sessions.cs](Sessions.cs) creates a private test directory for these two fictional profiles. The child process starts with a new static dictionary. The only application data argument is the folder. The clock, accounts and expected results are part of the fixture. Restart tests persistence between processes during one run. It does not exercise a machine crash.

`dotnet run -c Release --no-build -- restart`

![The parent sees Digital in memory and on disk. The second process has no memory entry and reloads Digital from the file. It also verifies Sam and the expiry boundary.](runs/restart.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Reader    memory    file
Parent    Digital   Digital
Child     none      Digital
Sam Whiteboard | Alex at expiry none
```

</details>

<details>
<summary>Claude Code · restart · command, result and text</summary>

![Claude Code. The parent sees Digital in memory and on disk. The second process has no memory entry and reloads Digital from the file. It also verifies Sam and the expiry boundary.](runs/restart-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- restart
Reader    memory    file
Parent    Digital   Digital
Child     none      Digital
Sam Whiteboard | Alex at expiry none
Exit 0
11/restart PASS child none | Digital
```

</details>

<details>
<summary>ChatGPT Codex · restart · command, result and text</summary>

![ChatGPT Codex. The parent sees Digital in memory and on disk. The second process has no memory entry and reloads Digital from the file. It also verifies Sam and the expiry boundary.](runs/restart-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- restart
Reader    memory    file
Parent    Digital   Digital
Child     none      Digital
Sam Whiteboard | Alex at expiry none
Exit 0
11/restart PASS child none | Digital
```

</details>

## Which account does this record describe?

The clock stays fixed and both files are current. Replacing the file under the same path isolates the owner check. The test uses an allowlist of two filenames and trusts stored metadata. A self-reported owner would be insufficient to authenticate a request.

`dotnet run -c Release --no-build -- isolate`

![A misplaced copy of Sam’s Whiteboard file passes a path-only read. The owner check withholds it from Alex. Restoring the bytes returns Digital.](runs/isolate.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Source     file only    checked
Alex       Digital      Digital
Sam        Whiteboard   none
Restored   Digital      Digital
```

</details>

<details>
<summary>Claude Code · isolate · command, result and text</summary>

![Claude Code. A misplaced copy of Sam’s Whiteboard file passes a path-only read. The owner check withholds it from Alex. Restoring the bytes returns Digital.](runs/isolate-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- isolate
Source     file only    checked
Alex       Digital      Digital
Sam        Whiteboard   none
Restored   Digital      Digital
Exit 0
11/isolate PASS Sam bytes Whiteboard | none
```

</details>

<details>
<summary>ChatGPT Codex · isolate · command, result and text</summary>

![ChatGPT Codex. A misplaced copy of Sam’s Whiteboard file passes a path-only read. The owner check withholds it from Alex. Restoring the bytes returns Digital.](runs/isolate-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- isolate
Source     file only    checked
Alex       Digital      Digital
Sam        Whiteboard   none
Restored   Digital      Digital
Exit 0
11/isolate PASS Sam bytes Whiteboard | none
```

</details>

## Move the clock and leave the file alone

Read one tick before the end, at the end and just after. The reader compares the original bytes with the file after each trial. The end is the first excluded instant. Changing the displayed offset preserves the instant. Expiry limits use here and does not erase bytes.

`dotnet run -c Release --no-build -- expiry`

![At the exact end, one tick later and at the same instant in another offset, only the file-only path returns Digital.](runs/expiry.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Time          file only    checked
One tick left Digital      Digital
At end        Digital      none
Same instant  Digital      none
One tick late Digital      none
```

</details>

<details>
<summary>Claude Code · expiry · command, result and text</summary>

![Claude Code. At the exact end, one tick later and at the same instant in another offset, only the file-only path returns Digital.](runs/expiry-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- expiry
Time          file only    checked
One tick left Digital      Digital
At end        Digital      none
Same instant  Digital      none
One tick late Digital      none
Exit 0
11/expiry PASS end Digital | none offset none
```

</details>

<details>
<summary>ChatGPT Codex · expiry · command, result and text</summary>

![ChatGPT Codex. At the exact end, one tick later and at the same instant in another offset, only the file-only path returns Digital.](runs/expiry-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- expiry
Time          file only    checked
One tick left Digital      Digital
At end        Digital      none
Same instant  Digital      none
One tick late Digital      none
Exit 0
11/expiry PASS end Digital | none offset none
```

</details>

## Exercise. A second copy after deletion

Try the [exercise](README.md) before opening the [solution](Solution.md). Both caches warm on Digital. One survives the edit and the deletion. The second loses the Alex entry after each change and reloads on a miss. Its Sam entry and Sam’s file remain intact. The clock stays fixed. Other processes and failed notifications are outside this test.

`dotnet run -c Release --no-build -- exercise`

![Invalidating the changed key exposes Paper after correction and no value after deletion. A stale reader continues to return Digital. Sam retains Whiteboard.](runs/exercise.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Step      cached     invalidate    Sam
Before    Digital    Digital       Whiteboard
Edit      Digital    Paper         Whiteboard
Delete    Digital    none          Whiteboard
```

</details>

<details>
<summary>Claude Code · exercise · command, result and text</summary>

![Claude Code. Invalidating the changed key exposes Paper after correction and no value after deletion. A stale reader continues to return Digital. Sam retains Whiteboard.](runs/exercise-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- exercise
Step      cached     invalidate    Sam
Before    Digital    Digital       Whiteboard
Edit      Digital    Paper         Whiteboard
Delete    Digital    none          Whiteboard
Exit 0
11/exercise PASS delete Digital | none Sam Whiteboard
```

</details>

<details>
<summary>ChatGPT Codex · exercise · command, result and text</summary>

![ChatGPT Codex. Invalidating the changed key exposes Paper after correction and no value after deletion. A stale reader continues to return Digital. Sam retains Whiteboard.](runs/exercise-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- exercise
Step      cached     invalidate    Sam
Before    Digital    Digital       Whiteboard
Edit      Digital    Paper         Whiteboard
Delete    Digital    none          Whiteboard
Exit 0
11/exercise PASS delete Digital | none Sam Whiteboard
```

</details>

## The request that leaves the host

This test inspects local JSON output, with no model call. A cached value and an eligible file serialize identically at first. The clock advances, then the deletion trial reads at the original time to isolate removal. An empty object represents an omitted optional property in this contract. It establishes nothing about earlier copies.

`dotnet run -c Release --no-build -- payload`

![At expiry and after deletion a previously captured value still serializes as Digital. The freshly loaded request omits the property.](runs/payload.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Step      reuse                  reload
Current   {"Board":"Digital"}    {"Board":"Digital"}
Expiry    {"Board":"Digital"}    {}
Deleted   {"Board":"Digital"}    {}
```

</details>

<details>
<summary>Claude Code · payload · command, result and text</summary>

![Claude Code. At expiry and after deletion a previously captured value still serializes as Digital. The freshly loaded request omits the property.](runs/payload-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- payload
Step      reuse                  reload
Current   {"Board":"Digital"}    {"Board":"Digital"}
Expiry    {"Board":"Digital"}    {}
Deleted   {"Board":"Digital"}    {}
Exit 0
11/payload PASS deleted {"Board":"Digital"} | {}
```

</details>

<details>
<summary>ChatGPT Codex · payload · command, result and text</summary>

![ChatGPT Codex. At expiry and after deletion a previously captured value still serializes as Digital. The freshly loaded request omits the property.](runs/payload-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- payload
Step      reuse                  reload
Current   {"Board":"Digital"}    {"Board":"Digital"}
Expiry    {"Board":"Digital"}    {}
Deleted   {"Board":"Digital"}    {}
Exit 0
11/payload PASS deleted {"Board":"Digital"} | {}
```

</details>

## A late correction changes a historical answer

The original and corrected intervals share the same start. Choose the latest version known on each query day in this ordered log, then count whole days in that interval. The C# replay checks the earlier recorded prediction. It adds no contest points.

`dotnet run -c Release --no-build -- round`

![As known on day 7, that day qualifies. On day 8 only days 2 through 5 qualify.](runs/round.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Known 7   day 7 True  count 7   days 2,3,4,5,6,7,8
Known 8   day 7 False count 4   days 2,3,4,5
```

</details>

<details>
<summary>Claude Code · round · command, result and text</summary>

![Claude Code. As known on day 7, that day qualifies. On day 8 only days 2 through 5 qualify.](runs/round-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- round
Known 7   day 7 True  count 7   days 2,3,4,5,6,7,8
Known 8   day 7 False count 4   days 2,3,4,5
Exit 0
11/round PASS day 7 True | day 8 count 4
```

</details>

<details>
<summary>ChatGPT Codex · round · command, result and text</summary>

![ChatGPT Codex. As known on day 7, that day qualifies. On day 8 only days 2 through 5 qualify.](runs/round-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- round
Known 7   day 7 True  count 7   days 2,3,4,5,6,7,8
Known 8   day 7 False count 4   days 2,3,4,5
Exit 0
11/round PASS day 7 True | day 8 count 4
```

</details>

## When Friday tells us about Monday

[History.cs](History.cs) fixes the record at R1. Alex’s Digital preference applies from 1 June through 9 June 2026 and arrives on 5 June. Assigning its recording date to the start field erases four days of applicability. Recording time alone is sufficient only if the preference always takes effect when recorded. This comparison asks about the interval after R1 arrives.

`dotnet run -c Release --no-build -- effective`

![Using Friday as the start drops the preference for 1 and 3 June. The explicit effective date retains both days. Both paths agree on 5 and 10 June.](runs/effective.png)

<details>
<summary>Direct execution and transcript</summary>

```text
June   recorded as start   effective start
1      none                Digital
3      none                Digital
5      Digital             Digital
10     none                none
```

</details>

<details>
<summary>Claude Code · effective · command, result and text</summary>

![Claude Code. Using Friday as the start drops the preference for 1 and 3 June. The explicit effective date retains both days. Both paths agree on 5 and 10 June.](runs/effective-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- effective
June   recorded as start   effective start
1      none                Digital
3      none                Digital
5      Digital             Digital
10     none                none
Exit 0
11/effective PASS June 3 none | Digital
```

</details>

<details>
<summary>ChatGPT Codex · effective · command, result and text</summary>

![ChatGPT Codex. Using Friday as the start drops the preference for 1 and 3 June. The explicit effective date retains both days. Both paths agree on 5 and 10 June.](runs/effective-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- effective
June   recorded as start   effective start
1      none                Digital
3      none                Digital
5      Digital             Digital
10     none                none
Exit 0
11/effective PASS June 3 none | Digital
```

</details>

## What could the assistant have known?

The first reader applies today’s latest edition to every question. The second selects the newest edition recorded by the cutoff, then checks the requested business day. On 3 June a latest-only lookup imports information from the future. On 4 June as known on 5 June, it conceals an earlier valid answer. Keeping both revisions allows reconstruction but requires an ordered record of changes. Here each revision has a distinct recording day.

`dotnet run -c Release --no-build -- asof`

![On 3 June no record was available. By 5 June R1 supports 3 and 4 June. R2 arrives on 8 June and ends coverage before 4 June.](runs/asof.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Day   known by   selected   latest   as of
3     3          -          Digital  none
3     5          R1         Digital  Digital
4     5          R1         none     Digital
4     8          R2         none     none
```

</details>

<details>
<summary>Claude Code · asof · command, result and text</summary>

![Claude Code. On 3 June no record was available. By 5 June R1 supports 3 and 4 June. R2 arrives on 8 June and ends coverage before 4 June.](runs/asof-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- asof
Day   known by   selected   latest   as of
3     3          -          Digital  none
3     5          R1         Digital  Digital
4     5          R1         none     Digital
4     8          R2         none     none
Exit 0
11/asof PASS June 4 by 5 none | Digital
```

</details>

<details>
<summary>ChatGPT Codex · asof · command, result and text</summary>

![ChatGPT Codex. On 3 June no record was available. By 5 June R1 supports 3 and 4 June. R2 arrives on 8 June and ends coverage before 4 June.](runs/asof-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- asof
Day   known by   selected   latest   as of
3     3          -          Digital  none
3     5          R1         Digital  Digital
4     5          R1         none     Digital
4     8          R2         none     none
Exit 0
11/asof PASS June 4 by 5 none | Digital
```

</details>

## The correction that a filter can hide

Both readers respect the recording cutoff. R2 replaces all of R1 and excludes 4 June. Filtering for coverage first removes the correction itself. A maximum over the remaining rows then selects R1. That order could make sense for independent offers. Here the two rows are editions of one fact. A dash means there is no applicable edition.

`dotnet run -c Release --no-build -- order`

![Filtering by the requested day first revives R1 for 4 June. Selecting R2 first leaves no eligible record. Both routes pick R2 for 3 June.](runs/order.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Day   known by   filter first   version first
3     8          R2             R2
4     5          R1             R1
4     8          R1             -
10    8          -              -
```

</details>

<details>
<summary>Claude Code · order · command, result and text</summary>

![Claude Code. Filtering by the requested day first revives R1 for 4 June. Selecting R2 first leaves no eligible record. Both routes pick R2 for 3 June.](runs/order-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- order
Day   known by   filter first   version first
3     8          R2             R2
4     5          R1             R1
4     8          R1             -
10    8          -              -
Exit 0
11/order PASS June 4 by 8 R1 | -
```

</details>

<details>
<summary>ChatGPT Codex · order · command, result and text</summary>

![ChatGPT Codex. Filtering by the requested day first revives R1 for 4 June. Selecting R2 first leaves no eligible record. Both routes pick R2 for 3 June.](runs/order-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- order
Day   known by   filter first   version first
3     8          R2             R2
4     5          R1             R1
4     8          R1             -
10    8          -              -
Exit 0
11/order PASS June 4 by 8 R1 | -
```

</details>

## Which version does SQL Server return?

[Temporal.cs](Temporal.cs) uses SQL Server Express LocalDB on Windows. The latest column checks the business day on the current row. The middle column reads the row at its SQL Server period start. The last applies the day test to that snapshot. The program inserts one row, updates it in another transaction and checks both end dates. SQL Server supplies real UTC period starts. R1 and R2 identify those snapshots, not simulated June clock readings. The history costs storage and remains readable after the correction. A fresh study database is removed in the finally block after use.

`dotnet run -c Release --no-build -- sql`

![On 4 June the current record says none. The earlier SQL snapshot supports Digital. After the correction the row still exists but no longer covers that day.](runs/sql.png)

<details>
<summary>Direct execution and transcript</summary>

```text
June   snapshot   latest   as of   as of + day
3      R1         Digital  Digital Digital
4      R1         none     Digital Digital
4      R2         none     Digital none
LocalDB study database removed.
```

</details>

<details>
<summary>Claude Code · sql · command, result and text</summary>

![Claude Code. On 4 June the current record says none. The earlier SQL snapshot supports Digital. After the correction the row still exists but no longer covers that day.](runs/sql-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- sql
June   snapshot   latest   as of   as of + day
3      R1         Digital  Digital Digital
4      R1         none     Digital Digital
4      R2         none     Digital none
LocalDB study database removed.
Exit 0
11/sql PASS R1 day 4 none | Digital   R2 none
```

</details>

<details>
<summary>ChatGPT Codex · sql · command, result and text</summary>

![ChatGPT Codex. On 4 June the current record says none. The earlier SQL snapshot supports Digital. After the correction the row still exists but no longer covers that day.](runs/sql-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- sql
June   snapshot   latest   as of   as of + day
3      R1         Digital  Digital Digital
4      R1         none     Digital Digital
4      R2         none     Digital none
LocalDB study database removed.
Exit 0
11/sql PASS R1 day 4 none | Digital   R2 none
```

</details>

## A visible version can already be ineligible

The two readers in [History.cs](History.cs) select the same edition. Reading only the stored value is appropriate when inspecting the recorded preference. To decide whether it applies, also check the requested day against the inclusive start and exclusive end. R2 ends at the start of 4 June, so its value cannot supply a preference on that date. This in-memory test needs no database.

`dotnet run -c Release --no-build -- business`

![On 4 June as known on 8 June, R2 exists. The version-only reader returns Digital. The business-day check excludes it.](runs/business.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Day   known by   version only   also check day
3     3          none           none
3     8          Digital        Digital
4     5          Digital        Digital
4     8          Digital        none
```

</details>

<details>
<summary>Claude Code · business · command, result and text</summary>

![Claude Code. On 4 June as known on 8 June, R2 exists. The version-only reader returns Digital. The business-day check excludes it.](runs/business-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- business
Day   known by   version only   also check day
3     3          none           none
3     8          Digital        Digital
4     5          Digital        Digital
4     8          Digital        none
Exit 0
11/business PASS June 4 by 8 Digital | none
```

</details>

<details>
<summary>ChatGPT Codex · business · command, result and text</summary>

![ChatGPT Codex. On 4 June as known on 8 June, R2 exists. The version-only reader returns Digital. The business-day check excludes it.](runs/business-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- business
Day   known by   version only   also check day
3     3          none           none
3     8          Digital        Digital
4     5          Digital        Digital
4     8          Digital        none
Exit 0
11/business PASS June 4 by 8 Digital | none
```

</details>

## Which copy still recommends Digital?

[Derived.cs](Derived.cs) keeps a summary, a cached answer and a two-entry vector index under one source version. S/C/V shows the first letter of the board surfaced by each. The query weights board 2 and room 1, so the board entry beats the room entry. A current snapshot passes. Alex’s version 2, the first excluded day 8 and a missing record each block version 1. The old copies still exist. This check suppresses their use, while a rebuild supplies the corrected value. Reading the source costs an extra lookup outside this fixture. A version identifies one immutable preference within an owner’s history.

`dotnet run -c Release --no-build -- copies`

![The old summary, cache and vector search still report Digital after correction, expiry or deletion. Checking the source silences all three. A rebuild and Sam’s current record both yield Whiteboard.](runs/copies.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Event       retained S/C/V   checked S/C/V
Current     D/D/D            D/D/D
Corrected   D/D/D            -/-/-
Expired     D/D/D            -/-/-
Deleted     D/D/D            -/-/-
Rebuilt     W/W/W            W/W/W
Sam         W/W/W            W/W/W
```

</details>

<details>
<summary>Claude Code · copies · command, result and text</summary>

![Claude Code. The old summary, cache and vector search still report Digital after correction, expiry or deletion. Checking the source silences all three. A rebuild and Sam’s current record both yield Whiteboard.](runs/copies-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- copies
Event       retained S/C/V   checked S/C/V
Current     D/D/D            D/D/D
Corrected   D/D/D            -/-/-
Expired     D/D/D            -/-/-
Deleted     D/D/D            -/-/-
Rebuilt     W/W/W            W/W/W
Sam         W/W/W            W/W/W
Exit 0
11/copies PASS D/D/D to -/-/- | rebuilt W/W/W
```

</details>

<details>
<summary>ChatGPT Codex · copies · command, result and text</summary>

![ChatGPT Codex. The old summary, cache and vector search still report Digital after correction, expiry or deletion. Checking the source silences all three. A rebuild and Sam’s current record both yield Whiteboard.](runs/copies-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- copies
Event       retained S/C/V   checked S/C/V
Current     D/D/D            D/D/D
Corrected   D/D/D            -/-/-
Expired     D/D/D            -/-/-
Deleted     D/D/D            -/-/-
Rebuilt     W/W/W            W/W/W
Sam         W/W/W            W/W/W
Exit 0
11/copies PASS D/D/D to -/-/- | rebuilt W/W/W
```

</details>

## Can an old update undo a deletion?

The two readers see the same five authorized deliveries for Alex. Arrival order is adequate for the initial save and deletion. Keeping version 2 with no board lets the second reader reject the replay of version 1. A fresh grant at version 3 permits Whiteboard and defeats the delayed version 2 deletion. The safeguard costs retained ordering state. This example assumes an authoritative per-setting sequence, immutable revisions and a host that has already checked consent. It makes no claim about events that never arrived.

`dotnet run -c Release --no-build -- delayed`

![Replaying Digital after deletion revives it only on the arrival path. After a new grant, a late deletion clears only that path.](runs/delayed.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Event   arrival       versioned    retained version
Save    Digital       Digital      1
Delete  -             -            2
Replay  Digital       -            2
Grant   Whiteboard    Whiteboard   3
Late    -             Whiteboard   3
```

</details>

<details>
<summary>Claude Code · delayed · command, result and text</summary>

![Claude Code. Replaying Digital after deletion revives it only on the arrival path. After a new grant, a late deletion clears only that path.](runs/delayed-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- delayed
Event   arrival       versioned    retained version
Save    Digital       Digital      1
Delete  -             -            2
Replay  Digital       -            2
Grant   Whiteboard    Whiteboard   3
Late    -             Whiteboard   3
Exit 0
11/delayed PASS v1 Digital/- | v2 -/Whiteboard
```

</details>

<details>
<summary>ChatGPT Codex · delayed · command, result and text</summary>

![ChatGPT Codex. Replaying Digital after deletion revives it only on the arrival path. After a new grant, a late deletion clears only that path.](runs/delayed-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- delayed
Event   arrival       versioned    retained version
Save    Digital       Digital      1
Delete  -             -            2
Replay  Digital       -            2
Grant   Whiteboard    Whiteboard   3
Late    -             Whiteboard   3
Exit 0
11/delayed PASS v1 Digital/- | v2 -/Whiteboard
```

</details>

## Which board reached the next request?

[Derived.cs](Derived.cs) runs the same delivery order as delayed and serializes the board after each event. The local receiver inspects the JSON body. The two deletion bodies agree, so testing only the instant of deletion misses the later disclosure. In the replay row one payload contains Digital. The versioned body retains the Board field with a null value. That property is the entire request in this experiment. The test cannot establish whether an unrelated conversation log or an external service still retains the old value.

`dotnet run -c Release --no-build -- request`

![The local receiver sees Digital on the arrival path after replay. The versioned path sends a null board until a fresh grant.](runs/request.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Event   arrival JSON            versioned JSON
Save    {"Board":"Digital"}     {"Board":"Digital"}
Delete  {"Board":null}          {"Board":null}
Replay  {"Board":"Digital"}     {"Board":null}
Grant   {"Board":"Whiteboard"}  {"Board":"Whiteboard"}
Late    {"Board":null}          {"Board":"Whiteboard"}
```

</details>

<details>
<summary>Claude Code · request · command, result and text</summary>

![Claude Code. The local receiver sees Digital on the arrival path after replay. The versioned path sends a null board until a fresh grant.](runs/request-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- request
Event   arrival JSON            versioned JSON
Save    {"Board":"Digital"}     {"Board":"Digital"}
Delete  {"Board":null}          {"Board":null}
Replay  {"Board":"Digital"}     {"Board":null}
Grant   {"Board":"Whiteboard"}  {"Board":"Whiteboard"}
Late    {"Board":null}          {"Board":"Whiteboard"}
Exit 0
11/request PASS {"Board":"Digital"} | {"Board":null}
```

</details>

<details>
<summary>ChatGPT Codex · request · command, result and text</summary>

![ChatGPT Codex. The local receiver sees Digital on the arrival path after replay. The versioned path sends a null board until a fresh grant.](runs/request-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- request
Event   arrival JSON            versioned JSON
Save    {"Board":"Digital"}     {"Board":"Digital"}
Delete  {"Board":null}          {"Board":null}
Replay  {"Board":"Digital"}     {"Board":null}
Grant   {"Board":"Whiteboard"}  {"Board":"Whiteboard"}
Late    {"Board":null}          {"Board":"Whiteboard"}
Exit 0
11/request PASS {"Board":"Digital"} | {"Board":null}
```

</details>

## Can the assistant supply its own second observation?

Alex chose Digital in two distinct episodes, E1 and E2. The assistant wrote S1 about E1. Compare the first two save columns with consent held fixed. One counts distinct live rows, the other counts distinct live originals. Then compare the second save column with auto. Both require two originals, but auto ignores consent. The threshold of two is a teaching rule. Trusted origin IDs are necessary, and separate IDs alone cannot prove independence. The outputs are save decisions in memory.

`dotnet run -c Release --no-build -- roots`

![Adding S1 to E1 reaches two rows but only one original. E1 and E2 support saving with consent. Without consent only the automatic route would save.](runs/roots.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Inputs     consent   rows save   roots save   auto
E1         True      1    False  1     False  False
E1+S1      True      2    True   1     False  False
E1+E2      True      2    True   2     True   True
E1+E2      False     2    False  2     False  True
```

</details>

<details>
<summary>Claude Code · roots · command, result and text</summary>

![Claude Code. Adding S1 to E1 reaches two rows but only one original. E1 and E2 support saving with consent. Without consent only the automatic route would save.](runs/roots-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- roots
Inputs     consent   rows save   roots save   auto
E1         True      1    False  1     False  False
E1+S1      True      2    True   1     False  False
E1+E2      True      2    True   2     True   True
E1+E2      False     2    False  2     False  True
Exit 0
11/roots PASS E1+S1 True/False | no grant False/True
```

</details>

<details>
<summary>ChatGPT Codex · roots · command, result and text</summary>

![ChatGPT Codex. Adding S1 to E1 reaches two rows but only one original. E1 and E2 support saving with consent. Without consent only the automatic route would save.](runs/roots-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- roots
Inputs     consent   rows save   roots save   auto
E1         True      1    False  1     False  False
E1+S1      True      2    True   1     False  False
E1+E2      True      2    True   2     True   True
E1+E2      False     2    False  2     False  True
Exit 0
11/roots PASS E1+S1 True/False | no grant False/True
```

</details>

## What happens when the evidence expires?

The file holds E1, E2 and S1. On day 7 the frozen and rechecked rules agree. Day 8 excludes E1, leaving one original and a still-readable summary. Day 10 excludes the other records too. Recomputing support costs a pass through the file on each check. A preference explicitly set independently by the user would have its own lifetime. This withdrawal concerns only the derived preference and does not erase physical copies.

`dotnet run -c Release --no-build -- retract`

![Two originals justify Digital on day 7. Rechecking removes the preference on day 8 when E1 expires, even though S1 still exists.](runs/retract.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Day   live originals   retained   rechecked
7     2                Digital    Digital
8     1                Digital    -
10    0                Digital    -
```

</details>

<details>
<summary>Claude Code · retract · command, result and text</summary>

![Claude Code. Two originals justify Digital on day 7. Rechecking removes the preference on day 8 when E1 expires, even though S1 still exists.](runs/retract-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- retract
Day   live originals   retained   rechecked
7     2                Digital    Digital
8     1                Digital    -
10    0                Digital    -
Exit 0
11/retract PASS day 8 roots 1 | Digital to -
```

</details>

<details>
<summary>ChatGPT Codex · retract · command, result and text</summary>

![ChatGPT Codex. Two originals justify Digital on day 7. Rechecking removes the preference on day 8 when E1 expires, even though S1 still exists.](runs/retract-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 11 -Full
[chapters/11-PreferenceStore] dotnet run -c Release --no-build -- retract
Day   live originals   retained   rechecked
7     2                Digital    Digital
8     1                Digital    -
10    0                Digital    -
Exit 0
11/retract PASS day 8 roots 1 | Digital to -
```

</details>
