# Worked change

Insert this passage before P4.

```csharp
new("P9", "North", today, null, "B17 has a digital board.", new(4, 1)),
```

Expect eligible IDs `["P9", "P4", "P8"]`. Change the first two comparisons to expect `"P9", "P9"` each. Run once to observe the old ID tie-breaker fail. After `.OrderByDescending(hit => hit.Score)` insert

```csharp
.ThenByDescending(hit => hit.Item.From)
```

The room code now selects P9 by effective date. Keep the ID ordering as the final tie-breaker. A policy conflict without a recognized precedence rule should go to review.
