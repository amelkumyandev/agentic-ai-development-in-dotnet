# What changed the suggestion?

Run `dotnet run -c Release -- compare`, then use `routes` and `study` for follow-up cases. Each mode starts with new in-memory data. The [paired cases](Comparison.cs) check both outcomes and count actual note reads independently.

## Facts and time

Treating an unresolved field as optional admits Cedar. Treating a photo as proof invents a digital requirement and admits Birch. Keeping the uncertainty asks the organizer in both cases. Optional really does admit Cedar when explicitly confirmed. Greater precision costs another form choice, but can prevent confidently sending a team to the wrong room.

With a start of 13:01 and a room closing at 13:00, circular subtraction wraps to 23 hours 59 minutes. Compare endpoints first. A different error occurs at the other boundary. A strict greater-than check rejects an exact half hour. [Schedule.cs](Schedule.cs) requires a positive intersection of at least the requested length. A single prevalidated appointment slot needs less machinery.

## Authority and effects

Both variants refuse the unauthorized request. Prefetch has already called the reader once. Delaying the read until the guard succeeds leaves the count at zero. With permission both paths read once. A permission check after a read cannot recall disclosed data. Prefetch is reasonable only for information the caller is already permitted to receive.

[The trace cases](Examples.cs) also compare a fixed workflow, a single scripted extraction and a per-turn chooser with the same confirmed reference. All three need one read and two host turns. The form starts with a stronger fact. The exercise isolates two further rules. Distance breaks the tie with Birch and ordinal ID breaks the remaining tie with Pine. See the [solution](Solution.md).

## The cost of another read

[Information.cs](Information.cs) compares asking now with reading first. The first useful note saves five assigned minutes against six minutes spent on reads. Two useful notes save ten minutes against those same six. The first win is four minutes across the batch. A saved image raises the probability of digital equipment to three in four, yet leaves one valid whiteboard history. The cost of an interruption matters only among actions the organizer permits.

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build -- compare`

![Guarded reads stay at zero for a denied request. The time checks distinguish exact from disjoint windows.](runs/compare.png)

<details>
<summary>Read the output as text</summary>

```text
Case             Without            With
Digital          Birch              Birch
Unknown as any   Cedar              Ask
Photo as proof   Birch              Ask
Disjoint         Accept             Reject
Exact fit        Reject             Accept
Allowed          Suggest / reads=1  Suggest / reads=1
Denied           Refuse / reads=1   Refuse / reads=0
Add distance     Birch              Pine
Add room ID      Pine               Oak
```

</details>

`dotnet run -c Release --no-build -- routes`

![The three routes from the same reference use two turns and one read.](runs/routes.png)

<details>
<summary>Read the output as text</summary>

```text
Form | turns=1 reads=0 -> Birch at 13:00
Fixed | turns=2 reads=1 -> Birch at 13:00
Extract once | turns=2 reads=1 -> Birch at 13:00
Choose per turn | turns=2 reads=1 -> Birch at 13:00
Ambiguous | turns=2 reads=1 -> Which kind of board?
No access | turns=1 reads=0 -> Refused
Repeat read | turns=2 reads=1 -> Refused
Early search | turns=1 reads=0 -> Which kind of board?
Disputed label | turns=1 reads=0 -> Which kind of board?
A board | turns=1 reads=0 -> Which kind of board?
Optional | turns=1 reads=0 -> Cedar at 12:30
Whiteboard note | turns=2 reads=1 -> Cedar at 12:30
Move | turns=1 reads=0 -> Refused
```

</details>

`dotnet run -c Release --no-build -- study`

![Reading first saves four assigned minutes at two useful notes out of six.](runs/study.png)

<details>
<summary>Read the output as text</summary>

```text
Batch minutes for six requests
Resolved   Ask now   Read first
       0        30           36
       1        30           31
       2        30           26
       3        30           21
       4        30           16
       5        30           11
       6        30            6
First saving at 2/6.
P(digital | saved image) = 3/4
Board still unconfirmed. Ask the organizer.
```

</details>
