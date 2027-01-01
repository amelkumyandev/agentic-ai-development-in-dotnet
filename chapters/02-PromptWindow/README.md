# Chapter 2. What a language model sees

Will the model receive the word “Ask” if only nine input positions remain? Follow one request through tokenization, packing and a simulated host. Then check a tiny attention head against a full recomputation.

## Run on .NET 11

Open this folder. The [project](PromptWindow.csproj) uses C# 15, the Microsoft.ML.Tokenizers 2.0.0 library and its matching Cl100kBase data package. The [lock file](packages.lock.json) records all dependencies. Restore once with NuGet access. No model key, inference service or calendar is needed.

```sh
dotnet restore --locked-mode
dotnet run -c Release -- starter
dotnet run -c Release -- tokens
dotnet run -c Release -- sample
dotnet run -c Release -- compare
dotnet run -c Release -- cache
dotnet run -c Release -- paths
dotnet run -c Release
```

Omit the mode to run all checks. The [entry point](Program.cs) selects a stage and sets invariant culture. Every stage starts with new data. An unexpected result fails the run. An unknown mode returns exit code 2.

## What to inspect

- [Prompt.cs](Prompt.cs) assigns eight classroom IDs. Six positions hold the two required messages. The example is optional and indivisible. Allocate two slots for a result and three for a reply.
- [Tokens.cs](Tokens.cs) uses a real local tokenizer. The leading space changes the encoding of Birch. Counting four words as four tokens admits a request that takes eight positions.
- [Sampling.cs](Sampling.cs) uses constructed scores, a fixed draw and a check for overflow. Change one setting at a time.
- [Comparison.cs](Comparison.cs) tests the newest tokens against a protected prefix. Two scripted candidates then separate parseability, task correctness and simulated writes.
- [Decoder.cs](Decoder.cs) compares fresh projections against cached ones at each position. An edited room reverses the top choice if a stale entry survives.
- [Paths.cs](Paths.cs) adds probabilities for two spellings of a search and accounts for the incomplete path.
- [Boundaries.cs](Boundaries.cs) compares ordered words with counts, the length of two matching prefixes and both optional fit tests. Try `dotnet run -c Release -- bounds` after the exercise.

## Reproduce a failure and repair it

In a working copy of Decoder.cs, replace the call to `cache.RetainPrefix(edit);` with `cache.RetainPrefix(first);`. Run the cache stage. The original and edited strings have equal length, but the assertion rejects a reuse boundary of four. Restore the edited input and run twice. Both runs retain two positions and rebuild the other two. The maximum absolute error must stay within 1e-12 for every compared score.

## Exercise

Find the smallest window that can preserve all required text and both reserves. Check one slot less. Find the first size that can also keep the two-word example. See the [worked solution](Solution.md) and [paired results](Comparison.md).

[All projects](../../README.md) · [Chapter 3](../03-RequestReader/)
