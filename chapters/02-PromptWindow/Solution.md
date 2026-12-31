# PromptWindow exercise solution

The rule and request consume six slots. The two reserves consume five more. Check the boundary with

```csharp
Check(10, "Example Birch", "Stop");
Check(11, "Example Birch", "Drop example");
Check(12, "Example Birch", "Drop example");
Check(13, "Example Birch", "Keep example");
```

At 11, the prompt fits exactly without the example. At 12 only one optional slot remains, so the complete example still cannot fit. At 13 both words fit.
