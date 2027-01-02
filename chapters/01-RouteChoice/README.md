# Chapter 1. When a workflow is enough

Six people have half an hour to meet. Can the program suggest a room from the request alone? Compare “a digital board,” “a board” and “the board we used.” Count how many times the program actually opens a meeting note.

For a blind prediction, play [Round 01](Comparison.md) before running `study` or the full suite.

## Run the example

From this directory with the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), run each stage separately or omit the last two arguments to run them all.

```sh
dotnet run -c Release -- starter
dotnet run -c Release -- rooms
dotnet run -c Release -- routes
dotnet run -c Release -- study
dotnet run -c Release
```

[RouteChoice.csproj](RouteChoice.csproj) builds a C# 15 console program. [Program.cs](Program.cs) selects the stage. Inputs are synthetic. The application needs no credentials, network service or calendar. It never reserves a room. Each run starts with fresh data. An unexpected result fails the run. An unknown mode exits with code 2.

## Follow the decisions

1. [Starter.cs](Starter.cs) reads [four rooms](Sample.cs). With six people and a digital board, Ash has too few seats, Cedar has the wrong board and Elm starts later than Birch. Change six to nine and no room qualifies.
2. [Schedule.cs](Schedule.cs) checks the common interval and the requested duration. A blank field produces a question. An explicit “no board required” admits Cedar at 12:30. Asking specifically for a room with no board would be a different rule.
3. [Host.cs](Host.cs) accepts a proposal, checks permission and allows at most one note read in two turns. [Examples.cs](Examples.cs) verifies the returned decision, turn count and calls to the reader. The extractor recognizes two literal phrases. The per-turn chooser is a script. Neither calls a model.
4. [Information.cs](Information.cs) charges one minute per lookup and five per question. For six requests, count every lookup and charge a question only when the note leaves the board unknown. These are assigned costs. In the second study, count meetings with an image, including those that look alike. Can a whiteboard photograph change the decision?

## Reproduce a failure and repair it

In a working copy of [Schedule.cs](Schedule.cs), change `end - start < duration` to `end - start <= duration`. Run the rooms stage. The first failed check is “No requirement.” Cedar’s exact half hour has been discarded, so Birch wins. Restore the strict less-than comparison. Run the rooms stage twice. Both runs should include the following lines.

```text
No requirement -> Cedar at 12:30
Whiteboard -> Cedar at 12:30
Only 15 min in Cedar -> No matching room
Later start -> Birch at 13:15
Boundary checks passed.
```

## Compare the routes

Run the routes stage. Compare the three rows starting with the same confirmed reference to last week. The form row already knows the board type. A turn counts an invocation of the next-step function. Initial extraction and organizer confirmation happen outside the counter.

```text
Fixed | turns=2 reads=1 -> Birch at 13:00
Extract once | turns=2 reads=1 -> Birch at 13:00
Choose per turn | turns=2 reads=1 -> Birch at 13:00
Ambiguous | turns=2 reads=1 -> Which kind of board?
No access | turns=1 reads=0 -> Refused
Repeat read | turns=2 reads=1 -> Refused
```

## Exercise

Two more eight-seat digital rooms, Pine and Oak, open at 13:00. Each is a 20-metre walk. Keep the earliest start as the primary rule. Break ties by distance and then by room ID using ordinal comparison. Keep Birch first and swap Pine and Oak. Predict the winner in both orders with time alone, with distance added and with all three keys. Check that the closer but later Elm still loses. Try the [worked solution](Solution.md) after writing your checks.

Run `dotnet run -c Release -- compare` for the [paired checks, screenshots and analysis](Comparison.md).

[All projects](../../README.md) · [Round 01 and evidence](Comparison.md) · [Worked solution](Solution.md) · [Chapter 2. What a language model sees](../02-PromptWindow/)
