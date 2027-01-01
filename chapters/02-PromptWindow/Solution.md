# How small can the window be?

The six required positions and five reserved positions sum to eleven. Twelve leaves room for only half the example. The first window that accepts both optional tokens has thirteen positions.

In [Prompt.cs](Prompt.cs) insert these lines at the start of `Run`. The checks compare the exact decoded text, including the rule, and enforce the reserves.

```csharp
Check(10, "Example Birch", "Stop");
Check(11, "Example Birch", "Drop example");
Check(12, "Example Birch", "Drop example");
Check(13, "Example Birch", "Keep example");
```

Run `dotnet run -c Release -- starter`. Then compare the 10-slot case with `dotnet run -c Release -- compare`. Keeping the tail alone emits five tokens. The complete rule is gone. A superficially successful fit can be worse than declining to send anything.

Try replacing `<=` with `<` in the optional block check. At thirteen slots the example fits exactly. The stricter comparison drops it and fails the last added check. Restore the inclusive comparison, rerun, then remove just the four added checks to reset. These totals belong to the classroom encoding. A different tokenizer or message envelope can change them.
