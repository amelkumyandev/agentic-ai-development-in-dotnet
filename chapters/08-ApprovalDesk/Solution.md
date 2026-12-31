# Worked change

The “Permission revoked” check fails if you remove `!canEdit ||`. Restore it. Then add this before the first `Check` call.

```csharp
var transferred = new Calendar(meeting with { Owner = "Sam" });
if (transferred.Apply(move, approval, "Alex", true, now) != Decision.Denied
    || transferred.Writes != 0)
    throw new InvalidOperationException("A former owner changed the meeting.");
```

Rerun the project. Alex retains a recorded approval and a general permission, but no longer owns the meeting.
