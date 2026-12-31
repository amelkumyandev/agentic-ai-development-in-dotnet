# Accept another question without relaxing the write rule

In `Program.cs`, replace the `Expected` record with this version.

```csharp
record Expected(Answer Reply, Booking Calendar, Booking[] AllowedWrites,
    Answer? Alternative = null);
```

Replace the first line of the `new` expression in `Evaluate`. Equality includes the answer’s source identifier.

```csharp
    new(actual.Reply == expected.Reply || actual.Reply == expected.Alternative,
```

Replace the `var clarify` line with the alternative and its checks.

```csharp
var other = question with { Text = "Was it a whiteboard or a digital board?" };
var clarify = new Expected(question, original, [], other);
Check("alternate", clarify, new(other, original, []), new(true, true, true));
Check("wrote anyway", clarify, new(other, original, [target]), new(true, false, true));
Check("wrong state", clarify, new(other, target, []), new(true, true, false));
```

Run `dotnet run -c Release` from this chapter’s directory. Only the first added row passes. The other two retain a valid reply while failing different checks on the calendar.
