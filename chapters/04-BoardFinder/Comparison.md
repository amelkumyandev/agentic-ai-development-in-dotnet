# Chapter 4. What can a second read establish?

A note says the team used a board in Cedar. The inventory lists a digital board and a whiteboard. Decide whether reading either record a second time can settle which board the team used.

Run `dotnet run -c Release` here. [Program.cs](Program.cs) starts each route with a new `Records` object for series S7. A turn lets the script propose one step. A read increments the record store’s counter. Rerun to clear all state.

## First decide who needs to choose

| Evidence | Always read both | Conditional C# | Scripted loop |
| --- | --- | --- | --- |
| Explicit digital use | Digital, 2 reads | Digital, 1 read | Digital, 1 read |
| Board unspecified | Ask, 2 reads | Ask, 2 reads | Ask, 2 reads |
| Digital installed, whiteboard used in the corridor | Whiteboard, 2 reads | Whiteboard, 1 read | Whiteboard, 1 read |

The first saving comes from a branch that tests whether the note already supplies the answer. The loop makes the same branch. On these fixtures it provides no additional read saving. The inventory makes the ambiguity concrete but never establishes actual use. If that is the only distinction the product needs, even the conditional route could ask immediately after the unclear note.

## Change one guard

`CompareGuard` runs each script twice against the unclear note. Only the guard named in the row changes. The three-turn outer bound and series check stay active throughout.

| Script and guard | Omit the guard | Keep the guard |
| --- | --- | --- |
| Repeat, source already read | Read limit, 3 turns, 2 reads | Repeated read, 2 turns, 1 read |
| Guess, require evidence | Digital, 2 turns, 1 read | Unsupported, 2 turns, 1 read |
| Normal, allow one read | Ask, 3 turns, 2 reads | Read limit, 2 turns, 1 read |

Without the repeated-source check the second read replaces the same dictionary entry. The dictionary still contains just one key. A test that counts distinct observations would miss the extra access. The store counter catches it.

The guess is harder to spot in telemetry. Both runs cost one read and two turns. Only the evidence check changes the answer. Replace the guess with the normal script to get a supported question. The last row deliberately gives each route an allowance of one. The unguarded route reaches a reasonable answer by spending twice that allowance.

## Decide when to change the design

Keep the explicit branch while the lookup choices stay this simple. Test a chooser again if notes begin pointing to different permitted sources. Hold the read limit constant and separately count supported answers and excess reads. Repeating a lookup might be useful after a source revision. In this fixed snapshot the source name identifies a record completely. With changing records, include the revision when deciding what counts as a repeat.

The [worked change](Solution.md) shows a different cost. Repairing a misspelled argument spends a turn without spending a read. A request for a different series is denied before that repair path.

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build`

![Duplicate detection saves one turn and one read. Evidence checking rejects a digital board guess with the same number of reads.](runs/default.png)

<details>
<summary>Read the output as text</summary>

```text
We used the digital board in Cedar. | fixed reads 2 | conditional reads 1
normal -> Outcome { Decision = Digital, Turns = 2, Reads = 1 }
We used the board in Cedar. | fixed reads 2 | conditional reads 2
normal -> Outcome { Decision = Ask, Turns = 3, Reads = 2 }
Cedar had a digital board. We used the whiteboard in the corridor. | fixed reads 2 | conditional reads 1
normal -> Outcome { Decision = Whiteboard, Turns = 2, Reads = 1 }
repeat -> Outcome { Decision = Repeated read, Turns = 2, Reads = 1 }
guess -> Outcome { Decision = Unsupported, Turns = 2, Reads = 1 }
extra -> Outcome { Decision = Read limit, Turns = 3, Reads = 2 }
foreign -> Outcome { Decision = Denied, Turns = 1, Reads = 0 }
correct -> Outcome { Decision = Digital, Turns = 3, Reads = 1 }
correct -> Outcome { Decision = Turn limit, Turns = 3, Reads = 2 }
without Duplicate -> Read limit | turns 3 | reads 2
with Duplicate -> Repeated read | turns 2 | reads 1
without Evidence -> Digital | turns 2 | reads 1
with Evidence -> Unsupported | turns 2 | reads 1
without Budget -> Ask | turns 3 | reads 2
with Budget -> Read limit | turns 2 | reads 1
```

</details>
