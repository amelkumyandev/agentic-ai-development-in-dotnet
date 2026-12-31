# RequestReader exercise solution

The fixture office uses UTC and its current date is 2026-12-30. Replace the early date branch with

```csharp
if (root.TryGetProperty("date", out var date))
{
    if (date.ValueKind != JsonValueKind.String || date.GetString() != "2026-12-30")
        return ("Date outside inventory", null);
    if (!root.TryGetProperty("zone", out var zone) ||
        zone.ValueKind != JsonValueKind.String || zone.GetString() != "UTC")
        return ("Ask for zone", null);
}
else if (root.TryGetProperty("zone", out _))
{
    return ("Ask for date", null);
}
```

Keep the existing date-without-zone check. Add

```csharp
await Check("""{"start":"13:00","end":"14:00","board":"digital","date":"2026-12-30","zone":"UTC"}""", "Search");
await Check("""{"start":"13:00","end":"14:00","board":"digital","date":"2026-12-31","zone":"UTC"}""", "Date outside inventory");
```

This narrow guard works because search still has exactly one day and one zone. A multi-day search would need to carry both fields in the query.
