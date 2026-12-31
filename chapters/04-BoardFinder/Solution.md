# BoardFinder exercise solution

The script asks for `notes` on the first turn of the correction scenario. Check the source against the allowlist before calling the store. Inside the invalid-source branch, the correction rule is

```csharp
if (scenario == "correct" && turn == 1)
    continue;
return Stop("Invalid argument");
```

The loop increments the turn on `continue`. The next request reads the note on turn two. A clear note permits an answer on turn three. An unclear note spends turn three on inventory and ends at `Turn limit` with two reads.

To observe the failure, temporarily replace the condition with `scenario == "retry" && turn == 1`. The first correction now fails on turn one. Restore the condition and rerun. A foreign series must still be denied immediately.
