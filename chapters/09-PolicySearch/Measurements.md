# Chapter 9. Search measurements

[GraphStudy.cs](GraphStudy.cs) supplies the data, exact reference, two graph searches and the timing loop. All three paths return ten integer IDs in order. The task here is to study the trade between fidelity to a reference ordering, latency and index representation. The approximate answers differ. These numbers cannot establish an equivalent-answer speedup.

## Reproduce the sample

Run in this directory in a fresh PowerShell session. The optional environment variable requests a CSV file of raw stopwatch ticks. The file must be new. Clear the variable before running other cases because effort also honors it.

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

Windows 10.0.26300 x64, PowerShell 7.7.0, Intel Core Ultra 7 255H, 16 logical processors, 33,197,715,456 bytes physical memory. SDK 11.0.101, C# 15, net11.0, runtime 11.0.1, Release, workstation garbage collection, tiered compilation off. One worker on a shared desktop. No pinned core, process isolation from other applications or fixed clock frequency. No network.

Each process constructs the same 256 eligible eight-dimensional records from seed 917, plus three excluded controls. Four topics have equal weight. The graph uses seed 901, four outgoing links at most per node per level, build width 48 and upper-layer query width one. Scan uses a bounded heap. Both graph settings use the same graph with a bottom-layer width of 10 or 40. These widths are local parameters. They are not Azure service settings.

Every path gets 960 warmups and 9,600 measured calls per process. Order rotates by round and query. Each call times Search including its working structures and result array. Construction, eligibility, serialization, validation, exporting and printing are outside. Timing includes clock overhead and any pause in the interval. The code compares every ordered answer to its own fixed reference and checks the scan against a full sort. See [case transcripts](Comparison.md).

## Five independent process launches

Times in microseconds. Each cell gives the 50th and 95th nearest-rank percentiles of all 9,600 observations for that method in one launch. Sort ticks, take positions 4,800 and 9,120 counted from one, then multiply by 1,000,000 and divide by the recorded frequency. In the CSV ef 0 denotes the scan.

| Launch | Scan | ef=10 | ef=40 |
| --- | --- | --- | --- |
| 1 | 10.60 / 11.60 | 4.70 / 5.60 | 12.60 / 15.60 |
| 2 | 12.60 / 13.80 | 5.60 / 7.20 | 15.30 / 22.70 |
| 3 | 12.80 / 20.60 | 5.90 / 11.90 | 16.60 / 38.30 |
| 4 | 22.50 / 30.90 | 11.40 / 32.40 | 35.60 / 102.00 |
| 5 | 14.10 / 15.60 | 6.30 / 8.50 | 17.40 / 28.40 |
| Median of five statistics | 12.80 / 15.60 | 5.90 / 8.50 | 16.60 / 28.40 |

All five launches are included. Launch four had a much longer tail on every path. These five observations describe variability on this machine. The data do not identify the cause. The two medians in a cell can come from different launches. They are neither pooled percentiles nor confidence intervals.

The scan representation takes 9,224 bytes. Adding graph links brings the serialized representation to 16,700 bytes for either width. These are the byte lengths written by the example, excluding the policy store and object overhead. Recall at ten was 40/40 for the reference, 20/40 at width ten and 32/40 at forty. Only four distinct questions were measured. Repeating them improves timing resolution without adding any new judgments about relevance.

[Microsoft on nearest neighbors](https://learn.microsoft.com/en-us/azure/search/vector-search-ranking) · [Stopwatch](https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.stopwatch)
