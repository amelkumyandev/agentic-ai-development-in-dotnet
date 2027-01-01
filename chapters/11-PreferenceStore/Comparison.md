# What does a saved preference still establish?

Alex saved Digital for future meetings, then asked for Whiteboard for one meeting. A file survives a restart. Which board should a new run use?

Run the checks from this project directory.

```sh
dotnet run -c Release
```

## Read the same bytes twice

[Program.cs](Program.cs) starts a second process to read the saved facts. [Comparison.cs](Comparison.cs) compares two ways to interpret Alex’s file. The first takes the board from any readable record in that location. The second calls the project’s normal load method. Both inspect the same contents at each step. A separate assertion verifies that reading leaves those contents unchanged.

| Record and observation time | File alone | Owner and expiry checked |
| --- | --- | --- |
| Alex, 4 June at 09:00 UTC | Digital | Digital |
| Alex, 5 June at 09:00 UTC | Digital | None |
| Sam’s bytes under Alex’s filename on 4 June | Whiteboard | None |
| Original bytes restored on 4 June | Digital | Digital |

The expiry check changes only the time. Alex authorized reuse until 09:00 on 5 June. At that instant the file still exists but its permission interval has ended. The third case goes back to 4 June and substitutes Sam’s still-current record. A date check alone would accept it. Comparing the owner to the requesting account catches a separate error. The fixture restores Alex’s bytes even when an assertion fails.

## Follow the lifetime of one instruction

A one-meeting request wins for that meeting. Saving it unconditionally would also change the value in the second process. The run checks that Digital survives both the one-off selection and a rejected attempt to replace it with Chalk. After deletion Alex has no stored answer and Sam still has Whiteboard.

Use an in-memory override if the preference ends with the meeting. Reusing a fact later requires retaining ownership, consent and time information and defining what deletion does to copies. The extra file reads in this comparison check consistency. They are outside the ordinary load method. The exercise demonstrates a second copy that can outlive deletion.

All writes use a fresh test directory removed on exit. The owner comparison assumes a trusted caller and trusted stored metadata. It cannot establish either identity on its own. The run has one writer and no concurrent updates. Rerun for a new directory and the same synthetic dates.

[Project guide](README.md)    [Worked exercise](Solution.md)

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build`

![After restart Alex gets Digital. The checked reader rejects expired and misfiled preferences, then accepts the restored record.](runs/default.png)

<details>
<summary>Read the output as text</summary>

```text
No consent to replace -> Digital
One meeting only -> Whiteboard
After restart -> Digital
Other account -> Whiteboard
At expiry -> none
Current | file only: Digital | owner and expiry: Digital
At expiry | file only: Digital | owner and expiry: none
Wrong owner | file only: Whiteboard | owner and expiry: none
Restored | file only: Digital | owner and expiry: Digital
After deletion -> none
Sam unaffected -> Whiteboard
```

</details>
