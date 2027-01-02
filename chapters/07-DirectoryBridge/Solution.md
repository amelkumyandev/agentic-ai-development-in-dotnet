# Chapter 7 exercise. Change one parameter

In this folder, run `dotnet run -c Release -- exercise`. [Program.cs](Program.cs) keeps Cedar as the string argument for every attempted call. The middle child uses the integer delegate in `ServeAsync`. The last child restores the original signature.

| Contract | Listed | By name | With contract check |
| --- | ---: | --- | --- |
| String | 2 | 1 call, Cedar | 1 call, Cedar |
| Integer | 2 | 1 call, tool error | 0 calls, Stop |
| String again | 2 | 1 call, Cedar | 1 call, Cedar |

Both paths get Cedar twice in the [recorded sequence](runs/exercise.txt). Name lookup makes three calls and the contract check makes two. Counting only successes hides the difference.

The two tools are `inventory` and `list_all`. Neither host chooses `list_all`. In the middle row the name and description match. The name-only host sends Cedar, which cannot supply the requested integer. The guarded host rejects the advertised schema before calling. Discovery still succeeds on both paths. A tool error counts as an attempted call. It provides no general proof about effects.

Keep the input and metadata fixed when testing the repair. Substituting an arbitrary room number would change the question. If a directory really migrates to numbers, the application needs a reviewed way to map a name to that service’s current identifier. This exercise has no such mapping.

In a disposable copy, replace only `JsonElement.DeepEquals(expected.RootElement, tool.JsonSchema)` in `Allows` with `true`. Keep the description check. Run the exercise again. The first row passes. In the middle row the pinned path now sends Cedar and gets `1/Error` where the assertion expected `0/Stop`. The assertion derives its expectation from the server variant. Calling `Allows` to compute the answer key would let the same mistake pass twice.

Restore the comparison, rebuild and rerun the exercise. Compare all three rows with [both clients’ captures](Comparison.md).

[Chapter 7 project](README.md) · [Recorded comparisons](Comparison.md) · [All projects](../../README.md)
