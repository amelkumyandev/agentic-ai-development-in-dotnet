# RoomTools exercise solution

Extend the accepted input record.

```csharp
record Lookup(
    [property: JsonPropertyName("room")] string Room,
    [property: JsonPropertyName("floor")] int? Floor = null);
```

After the organizer and room check, before the store call, add

```csharp
if (input.Floor is not (null or 2))
    return ("Outside scope", null);
```

In this fixture, a missing or null floor means no preference. Keep the unknown-field and duplicate-property checks. Add

```csharp
Check("inventory", """{"room":"Cedar","floor":2}""", "Found", 1);
Check("inventory", """{"room":"Cedar","floor":3}""", "Outside scope", 0);
Check("inventory", """{"room":"Cedar","floor":2,"organizer":"organizer-B"}""", "Invalid arguments", 0);
```

The floor narrows a request that the account may already make. It grants no additional access.
