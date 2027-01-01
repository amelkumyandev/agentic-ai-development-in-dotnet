# Chapter 7 exercise. Change one parameter

In this folder, run `dotnet run -c Release -- exercise`. [Program.cs](Program.cs) sends a string every time. The middle child uses the integer delegate in ServeAsync. The last child restores the original signature.

| Contract | Listed | By name | With contract check |
| --- | ---: | --- | --- |
| String | 2 | 1 call, Cedar | 1 call, Cedar |
| Integer | 2 | 1 call, tool error | 0 calls, Stop |
| String again | 2 | 1 call, Cedar | 1 call, Cedar |

The two tools are inventory and list_all. Neither host chooses list_all. In the middle row the name and description match. The name-only host sends Cedar, which cannot supply the requested integer. The guarded host rejects the advertised schema before calling. Discovery still succeeds on both paths. A tool error counts as an attempted call. It provides no general proof about effects.

Keep the input and metadata fixed when testing the repair. Substituting an arbitrary room number would change the question. If a directory really migrates to numbers, the application needs a reviewed way to map a name to that service’s current identifier. This exercise has no such mapping.

In a disposable copy, replace the schema comparison in Allows with `true`, preserving the description check. Run the exercise again. The middle pinned assertion should fail. Restore the comparison and rebuild. Compare the [captured runs](Comparison.md).
