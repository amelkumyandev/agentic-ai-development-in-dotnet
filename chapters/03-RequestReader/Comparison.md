# Chapter 3. Which reply may start a search?

The organizer selected 13:00–14:00 and a digital board on a form. The model returns a whiteboard request for the right hour. Both words are legal. Should the office report that it has no matching room?

Run `dotnet run -c Release` here. In [Program.cs](Program.cs), `Reply` asks the same scripted client for one complete reply. `Compare` gives that reply to three increasingly strict checks. Each surviving query searches the same one-slot inventory. Rerun to restore the cases.

## Hold the reply still

The fields check requires a JSON object with three strings and parseable times. The domain check adds a same-day interval and an allowed board type. The last check compares all three fields with the organizer’s independent confirmation. Each cell gives the decision and the number of searches.

| Reply | Fields only | Add domain checks | Add confirmation |
| --- | --- | --- | --- |
| 13:00–14:00, digital | Found, 1 | Found, 1 | Found, 1 |
| 13:00–12:00, digital | No match, 1 | End must follow start, 0 | End must follow start, 0 |
| 13:00–14:00, whiteboard | No match, 1 | No match, 1 | Confirm request, 0 |
| 13:00–14:00, null board | Clarify board, 0 | Clarify board, 0 | Clarify board, 0 |

## Explain the first differing line

For the reversed interval both time strings parse. The search routine compares the resulting record with a single available slot and finds no match. The user could reasonably hear this as a shortage of rooms. The error was already present before inventory ran. The ordering test in `Validate` catches it while the host still knows which field needs repair.

Change only the board. A valid whiteboard request passes every domain check. The mismatch becomes visible in `Confirm` because the host has a second source of information. Comparing the reply with a second copy of itself would always pass. Correct the proposed board to digital and all three routes find the same slot.

First inspect the null case if a new guard appears to save many reads. It already stopped at the fields check, so neither later check deserves credit for avoiding that call. The earlier examples also distinguish a missing property from an explicit null, reject malformed JSON and defer dated requests to the zone exercise.

## Choose the boundary

For a form with every value already confirmed, search directly from the form. Extraction earns its cost when it reduces typing or proposes missing values. If only free text exists, the independent confirmation used here costs an extra interaction. Ask about the disputed field before treating it as settled. The [chat client interface](https://learn.microsoft.com/en-us/dotnet/ai/ichatclient) lets the example replay replies reproducibly. These cases establish parser and host behavior. They supply no estimate of how often a deployed model reverses times.

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build`

![The reversed interval and substituted board both waste a search. Domain checks catch the reversal. Confirmation catches the board change.](runs/default.png)

<details>
<summary>Read the output as text</summary>

```text
{"start":"13:00","end":"14:00","board":"digital"} -> Search
{"start":"13:00","end":"12:00","board":"digital"} -> End must follow start
{"start":"13:00","board":"digital"} -> Missing end
{"start":"13:00","end":null,"board":"digital"} -> Clarify end
{"start":"13:00","end":"14:00","board":"both"} -> Clarify board
{"start":"13:00","end":"14:00","board":"digital","date":"2026-12-30"} -> Ask for zone
incomplete -> Invalid JSON
matched | fields -> Found | searches 1
matched | domain -> Found | searches 1
matched | confirmed -> Found | searches 1
reversed | fields -> No match | searches 1
reversed | domain -> End must follow start | searches 0
reversed | confirmed -> End must follow start | searches 0
wrong board | fields -> No match | searches 1
wrong board | domain -> No match | searches 1
wrong board | confirmed -> Confirm request | searches 0
unknown | fields -> Clarify board | searches 0
unknown | domain -> Clarify board | searches 0
unknown | confirmed -> Clarify board | searches 0
```

</details>
