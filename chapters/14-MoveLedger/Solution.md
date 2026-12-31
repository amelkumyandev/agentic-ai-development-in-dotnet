# Worked change

Temporarily return `saved.Result` whenever an ID exists. The changed-room check fails because M7 now appears to confirm an action that never happened. Restore

```csharp
return saved.Command == move ? saved.Result : Status.Conflict;
```

The record comparison covers the meeting, version, time and room as well as the ID. Rerun all three schedules. Each must still have one receipt and one write.
