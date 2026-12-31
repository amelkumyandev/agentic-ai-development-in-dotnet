# RouteChoice exercise solution

After `.OrderBy(r => r.Start)`, insert

```csharp
.ThenBy(r => r.Metres)
.ThenBy(r => r.Id, StringComparer.Ordinal)
```

Add the following rooms at the start of `available`.

```csharp
new("Pine", new(13, 0), 8, Board.Digital, 20),
new("Oak",  new(13, 0), 8, Board.Digital, 20),
```

Change the first expected result to `"Oak at 13:00"`. Oak and Pine are closer than Birch. The ordinal comparison puts Oak first in either input order. Run again with the two additions reversed. The unresolved cases must still ask a question.
