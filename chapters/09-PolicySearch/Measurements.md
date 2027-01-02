# Chapter 9. Search measurements

Would you choose the faster search if it missed half the reference results? In [GraphStudy.cs](GraphStudy.cs), an exhaustive scan and two searches of the same graph each return ten eligible policy IDs for each of four queries. We measure **which IDs come back**, **whether the records carry the requested topic** and **how long the search takes** separately.

## Count the IDs by hand

In the [Pen trace](runs/graph.txt), ID 185 ranks third in the scan and first at `ef=10`. It still counts. The other shared IDs are 112 and 81. That makes three hits out of ten even though none of the three kept its rank. Here `ef` sets the number of candidates the graph search can retain at the bottom layer. The result limit stays at ten.

`Overlap` computes `result.Intersect(reference).Count()` for **one query at a time**. Recall at ten is that count divided by ten. In the [four-query totals](runs/effort.txt), add the four counts before dividing by 40. An ID that appears for two queries can contribute once to each. A single intersection of two combined lists would lose the query identity.

- At width 10, Pen, Lift, Video and Loop contribute 3, 4, 5 and 8 hits respectively. Recall is **(3 + 4 + 5 + 8) / 40 = 50%**.
- At width 40, the same queries contribute 8, 9, 5 and 10 hits. Recall is **(8 + 9 + 5 + 10) / 40 = 80%**.
- The scan defines the reference and recovers **40/40** by construction. A separate full sort checks its ordering.

Now hold Video fixed. Both widths recover five scan IDs, yet the [topic count](runs/relevance.txt) falls from eight to seven. A topic hit means the generator assigned that record the requested feature. It need not be a scan neighbor. In the recorded summary `Video recall 5/5 | topic 8/7` each slash separates the two search widths, with width 10 first. Each count has a denominator of ten. See [the two client runs](Comparison.md#do-better-neighbors-give-a-better-answer).

## Reproduce the sample

From this project directory, run `dotnet run -c Release -- effort` to check the stable counts. Use `measure` for local elapsed times. The five-launch procedure below writes raw stopwatch ticks to a new temporary directory. Run it in PowerShell 7.3 or later with the .NET 11 SDK. The script restores the three process settings even if a launch fails. Keep the CSV files to check the percentiles.

```powershell
$folder = [System.IO.Directory]::CreateTempSubdirectory('PolicySearch-').FullName
Write-Output $folder
$tiered = $env:DOTNET_TieredCompilation
$server = $env:DOTNET_gcServer
$export = $env:POLICYSEARCH_SAMPLES
try {
    $env:DOTNET_TieredCompilation = '0'
    $env:DOTNET_gcServer = '0'
    dotnet build -c Release --no-incremental
    if ($LASTEXITCODE) { throw 'Build failed' }
    foreach ($n in 1..5) {
        $env:POLICYSEARCH_SAMPLES = Join-Path $folder "sample$n.csv"
        dotnet run -c Release --no-build -- measure
        if ($LASTEXITCODE) { throw "Launch $n failed" }
    }
}
finally {
    $env:POLICYSEARCH_SAMPLES = $export
    $env:DOTNET_TieredCompilation = $tiered
    $env:DOTNET_gcServer = $server
}
```

Both `effort` and `measure` use the export setting. A nonempty path must name a new file on each run. The regular comparison runner uses `effort`, so leave the setting unset for normal replay.

<details>
<summary>Match the shorter five-launch listing in the book</summary>

Use this as an alternative to the temporary-directory version. Start a fresh PowerShell session in the project folder with the names `sample1.csv` through `sample5.csv` unused. The sample writer refuses to overwrite a file. Close that session after the run to discard the runtime settings. If a launch fails, stop and inspect the error before starting a fresh set.

```powershell
$env:DOTNET_TieredCompilation = '0'
$env:DOTNET_gcServer = '0'
dotnet build -c Release --no-incremental
foreach ($n in 1..5) {
    $env:POLICYSEARCH_SAMPLES = Join-Path $PWD "sample$n.csv"
    dotnet run -c Release --no-build -- measure
}
Remove-Item Env:POLICYSEARCH_SAMPLES
```

</details>

## Recorded conditions

Windows 10.0.26300 x64, PowerShell 7.7.0, Intel Core Ultra 7 255H, 16 logical processors, 33,197,715,456 bytes physical memory. SDK 11.0.101, C# 15, net11.0, runtime 11.0.1, Release, workstation garbage collection, tiered compilation off. One worker on a shared desktop. No pinned core, process isolation from other applications or fixed clock frequency. No network.

Each process constructs the same 256 eligible eight-dimensional records from seed 917, plus three excluded controls. Four topics have equal weight. The graph uses seed 901, four outgoing links at most per node per level, build width 48 and upper-layer query width one. Scan uses a bounded heap. Both graph settings use the same graph with a bottom-layer width of 10 or 40. These widths are local parameters. They are not Azure service settings.

Each path sees 240 warmup rounds and 2,400 measured rounds of four queries per process. That gives 960 warmups and 9,600 timed calls per path. Five launches × three paths × 9,600 calls yield 144,000 durations. Order rotates by round and query. Each call times Search including its working structures and result array. Construction, eligibility, serialization, validation, exporting and printing are outside. Timing includes clock overhead and any pause in the interval. After stopping the clock, `SequenceEqual` checks the ordered IDs against a saved answer for **that method and query**. This catches a change between runs of one method. The cross-method overlap check above allows different ranks.

## Five independent process launches

A microsecond (µs) is one millionth of a second. Each cell gives the 50th and 95th nearest-rank percentiles of all 9,600 observations for that method in one launch. Sort ticks, take positions 4,800 and 9,120 counted from one, then multiply by 1,000,000 and divide by the recorded frequency. In the CSV, `ef=0` denotes the scan. Across the five launches, take the middle p50 and the middle p95 separately for each method. Pooling all launches would answer a different question.

| Launch | Scan | ef=10 | ef=40 |
| --- | --- | --- | --- |
| 1 | 20.90 / 29.40 | 8.70 / 19.20 | 24.90 / 60.30 |
| 2 | 15.80 / 18.10 | 6.90 / 10.40 | 19.10 / 34.60 |
| 3 | 15.50 / 16.90 | 6.70 / 8.10 | 18.10 / 25.40 |
| 4 | 16.50 / 18.20 | 7.10 / 9.40 | 19.50 / 31.70 |
| 5 | 21.20 / 24.50 | 9.20 / 14.90 | 25.90 / 49.00 |
| Median of five statistics | 16.50 / 18.20 | 7.10 / 10.40 | 19.50 / 34.60 |

The measurement session began at 2027-01-01 12:09 UTC. The [tested project](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/d5d04c0f9747ceef63d06aef2acead2dfcf3d993/chapters/09-PolicySearch) ran directly on the desktop, separately from both client runs.

The scan’s median p50 was 16.5 µs. Width 10 reached 7.1 µs and recovered 20 of the 40 reference IDs across the four queries. Width 40 recovered twelve more, but its median p50 rose to 19.5 µs. Width 40 finds all ten scan IDs for Loop. Neither width recovers all ten IDs on every query. For a caller who needs a useful policy, check the topic and supporting evidence before accepting the latency trade.

At width forty, p95 ranged from 25.4 µs in launch 3 to 60.3 µs in launch 1. We kept all five launches. These observations cannot tell us what caused the spread.

How often did a graph search have both a lower p50 and a lower p95 than the scan in the same launch? Width ten met that condition in all five launches and width forty in none. The last row takes each median separately, so different launches can supply the two medians in a cell. These summaries provide no confidence interval.

The scan representation takes 9,224 bytes. Adding graph links brings the serialized representation to 16,700 bytes for either width. These are the byte lengths written by the example, excluding the policy store and object overhead. Changing the width adds no further bytes to the stored graph. The graph costs 7,476 bytes more than the scan. The experiment used four distinct questions. Repeating them improves timing resolution without adding any new judgments about relevance.

[Chapter 9 project](README.md) · [Comparison guide](Comparison.md) · [Microsoft on nearest neighbors](https://learn.microsoft.com/en-us/azure/search/vector-search-ranking) · [Stopwatch](https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.stopwatch)
