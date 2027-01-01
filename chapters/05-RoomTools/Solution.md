# Which floor did the caller ask for?

Add a nullable floor to the request. For this inventory only, omission and explicit null mean no preference. In [Contracts.cs](Contracts.cs) the generated contract uses camel case.

```csharp
internal sealed record Lookup([property: JsonRequired] string Room, int? Floor = null);
```

Keep duplicate and unknown fields forbidden. In [Host.Execute](Host.cs), derive the eligible floor from the host’s account and the requested room before reading.

```csharp
int? floor = (caller, input.Room) switch
{
    ("A", "Cedar") => 2,
    ("B", "Birch") => 1,
    _ => null
};
if (floor is null || input.Floor is int f && f != floor)
    return new("Denied");
```

Run `dotnet run -c Release -- floor`. A requests Cedar. Omitting the floor, passing null or asking for floor 2 reads Cedar once. Floor 3, a text digit, two floor entries or a supplied organizer must produce no read. Even the correct floor for Birch cannot put it in A’s scope.

To see the difference, compare both older contracts with the extended column in [the actual runs](Comparison.md). Rejecting every new field loses a legitimate qualifier. Silently skipping it can answer the wrong question. If a later contract distinguishes “clear my preference” from “use the saved preference,” a nullable integer alone loses the distinction. Each run creates a fresh directory.
