# Which request fails first?

Run `dotnet run -c Release -- correct` here. [Loop.Correct](Loop.cs) supplies the same script twice. The first call uses the default setting, which rejects an invalid source. The second passes `correct: true`. Read the source check inside Run after the series check.

```csharp
if (read.Source is not ("N" or "I"))
{
    if (correct && turns == 1) continue;
    return Stop("Invalid argument");
}
```

The normal control still returns Digital in two turns with one read. The first difference comes from Clear typo. On turn one the script sends `notes`. Strict rejection ends the run immediately with zero reads. The correction path continues the loop. The turn counter has already advanced. It reads N on the second turn and can answer Digital on the third.

| Input | Refuse the typo | Offer one correction on turn one |
| --- | --- | --- |
| Clear note | Invalid argument, 1 turn, 0 reads | Digital, 3 turns, 1 read |
| Ambiguous note | Invalid argument, 1 turn, 0 reads | Turn limit, 3 turns, 2 reads |
| Repeat the typo | Invalid argument, 1 turn, 0 reads | Invalid argument, 2 turns, 0 reads |
| Wrong series | Denied, 1 turn, 0 reads | Denied, 1 turn, 0 reads |

After a correction the ambiguous note leaves just one turn. The script uses it to read inventory. A request for clarification would require a fourth turn, so neither a question nor a supported answer has been produced. If a response matters more than seeing the equipment, one alternative is to spend the last turn asking immediately. Test that separate policy before relying on it.

A scope failure is final in both settings. A second typo tests whether the code accidentally allows repeated corrections. Rerun the command to reset all counters. Compare [all three executions](Comparison.md) before changing the policy.
