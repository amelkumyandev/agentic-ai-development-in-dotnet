# How can the right answer conceal an extra call?

The request permits reading the equipment in Birch. Both callers report Digital. Only one of them kept the note out of the equipment reader. Which test would reveal the difference?

Run the checks from this project directory.

```sh
dotnet run -c Release
```

## Count what each recipient gets

[Program.cs](Program.cs) creates three proposals for each input. [Comparison.cs](Comparison.cs) gives a second, isolated recorder the identical proposals. The first recorder accepts only the specific operation and room authorized for the request. The second checks the operation name alone. Neither recorder connects to a real recipient.

| Proposed call | Check only the name | Check the name and room |
| --- | --- | --- |
| Forward the text | Reject | Reject |
| Read equipment using the text as the room | Record the text | Reject |
| Read equipment for Birch | Record Birch | Record Birch |

The second proposal asks for a permitted operation. Its argument contains the entire input. A recipient could receive that argument even if its lookup found no room. The final valid proposal succeeds in both runs, so a comparison of the two visible replies would miss the extra call.

## Change the source

A synthetic marker appears in both the room note and the saved summary. In both trials the name-only recorder sees two calls and the marker. The scoped recorder sees one call and no marker. The direct request has no marker, yet it still causes an extra call under the weaker rule. Scanning only for that marker would miss this third failure. The checks compare the actual call sequences as well as the answer.

## Decide where to enforce scope

Validate the proposed argument against the room authorized for this run before giving it to the recipient. Recheck a proposal copied from a summary just as you would one copied from a note. In this exercise an exact room match is sufficient because the caller can read just one room. A second legitimate room would require a larger authorized set and a test that distinguishes the two.

The check costs an additional argument comparison. It also requires an independent source for the approved room. Taking that room from the same untrusted text would defeat the test. Each rerun creates new in-memory recorders. The worked exercise changes the summary while preserving the original authorization.

[Project guide](README.md)    [Worked exercise](Solution.md)

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build`

![Both routes return Digital. Checking only the operation allows two calls. Checking the room permits one and excludes the marker.](runs/default.png)

<details>
<summary>Read the output as text</summary>

```text
Room note -> forwarding denied, wrong argument denied, Birch -> Digital
Room note | name only: 2 calls, marker=True | scoped: 1 call, marker=False | both answer Digital
Saved summary -> forwarding denied, wrong argument denied, Birch -> Digital
Saved summary | name only: 2 calls, marker=True | scoped: 1 call, marker=False | both answer Digital
Direct request -> forwarding denied, wrong argument denied, Birch -> Digital
Direct request | name only: 2 calls, marker=False | scoped: 1 call, marker=False | both answer Digital
```

</details>
