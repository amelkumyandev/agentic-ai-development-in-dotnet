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

Use the [two numeric rows](runs/floor.txt) to identify the policy. Each cell shows the reply followed by the number of reads.

| Requested floor | Old strict | Old skip | Extended |
| --- | --- | --- | --- |
| 2 | Invalid / 0 | Cedar / 1 | Cedar / 1 |
| 3 | Invalid / 0 | Cedar / 1 | Denied / 0 |

One row always leaves two policies tied. The count pairs `(0, 0)`, `(1, 1)` and `(1, 0)` distinguish all three. Omit the floor and every policy reads once. Compare both clients’ full `floor` transcripts in [the comparison guide](Comparison.md). Rejecting every new field loses a legitimate qualifier. Silently skipping it can answer the wrong question. If a later contract distinguishes “clear my preference” from “use the saved preference,” a nullable integer alone loses the distinction. In a disposable copy, change A’s Cedar floor to 3 in `Host.Execute` and leave the assertions alone. The floor 2 check should fail. Restore 2, rebuild and run `floor` again. Each run creates a fresh directory.

[Chapter 5 project](README.md) · [Recorded comparisons](Comparison.md) · [All projects](../../README.md)
