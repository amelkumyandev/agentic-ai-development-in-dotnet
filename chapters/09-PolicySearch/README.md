# Chapter 9. Retrieve evidence the user may see

[Open PolicySearch source](Program.cs)    [Project file](PolicySearch.csproj)

[Compare the two approaches](Comparison.md)    [Comparison checks](Comparison.cs)

Look for equipment in a dated, organization-specific set of synthetic room policies. Rank the same eligible passages by literal match and by cosine similarity, a comparison of vector directions.

Run from this folder with the .NET 11 SDK.

```shell
dotnet run -c Release
```

Only P4 and P8 qualify. Both methods return P4 for B17. For “digital board” the literal search abstains and the vector search returns P4. The fixture treats electronic displays as digital boards. Examine that assumption before relying on the answer. Neither method returns a catering policy.

The vectors and 0.9 cutoff are hand-picked teaching inputs. They provide no measurement of embedding quality. To expose an access failure, remove the organization filter and run again. The eligibility check stops before ranking. Restore the filter. Each run rebuilds the index.

**Exercise.** Prefer the most recently effective policy when scores tie.

[Check your solution](Solution.md).

[All chapter projects](../../README.md)    [Next chapter. How context drifts during a run](../10-ConstraintLedger/)
