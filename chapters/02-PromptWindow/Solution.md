# How small can the window be?

The six required positions and five reserved positions sum to eleven. Twelve leaves room for only half the example. The first window that accepts both optional tokens has thirteen positions.

Subtract the reserves before encoding the rule and request. The numbers below are the IDs in [the classroom vocabulary](Prompt.cs).

| Window | Input slots | IDs sent by `Pack` |
| --- | --- | --- |
| 10 | 5 | No send |
| 11 | 6 | `3 4 5 0 1 2` |
| 12 | 7 | `3 4 5 0 1 2` |
| 13 | 8 | `3 4 5 0 1 2 6 7` |

In [Prompt.cs](Prompt.cs) insert these lines at the start of `Run`. The checks compare the exact decoded text, including the rule, and enforce the reserves.

```csharp
Check(10, "Example Birch", "Stop");
Check(11, "Example Birch", "Drop example");
Check(12, "Example Birch", "Drop example");
Check(13, "Example Birch", "Keep example");
```

Run `dotnet run -c Release -- starter`. Then compare the 10-slot case with `dotnet run -c Release -- compare`. Keeping the tail alone emits five tokens. The [tail at ten](runs/compare.txt) keeps `Find a room Example Birch` and loses the entire rule. A second case loses just the verb. With a 14-position window and the longer example, the tail starts with `before booking`. Check both alongside the [strict and inclusive fit tests](runs/bounds.txt).

Try replacing `<=` with `<` in the optional block check. At thirteen slots the example fits exactly. The stricter comparison drops it and fails the last added check. Restore the inclusive comparison, rerun, then remove just the four added checks to reset. These totals belong to the classroom encoding. A different tokenizer or message envelope can change them.

[Chapter 2 project](README.md) · [Recorded comparisons](Comparison.md) · [All projects](../../README.md)
