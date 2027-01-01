# Chapter 5. Which room did the caller authorize?

A proposal contains two properties named `room`. The first says Birch and the second says Cedar. Only Cedar is in scope. Predict whether the store will see a read.

Run `dotnet run -c Release` here. The [comparison](Program.cs) sends the same JSON to the same `inventory` dispatcher twice. The host always supplies organizer A. Each invocation starts with a separate in-memory store. The label `relax Nothing` means both input checks are enabled.

## What changed at the store?

| Input | Omit one check | Keep both checks |
| --- | --- | --- |
| Birch followed by Cedar under the same property name | Allow duplicates. Found, 1 read | Invalid arguments, 0 reads |
| Cedar plus an organizer field claiming B | Skip unknown fields. Found, 1 read | Invalid arguments, 0 reads |
| Cedar only | Either relaxation. Found, 1 read | Found, 1 read |

The duplicate case exposes a loss of information. In this run the bound `Lookup` contains Cedar. The scope check sees one permitted room and the store returns eight seats. Once only the bound value remains, the scope check has no way to detect that the original proposal named Birch too. Rejecting duplicates during deserialization preserves that distinction.

The second case has a different cause. Skipping an unknown field discards the attempted override. Organizer A still owns the request and the lookup succeeds under A. A response containing eight seats alone would never tell us that the proposal exceeded the contract. Rejecting unmapped input makes that drift visible before dispatch.

## Which guard owns which failure?

The tool name check excludes `reserve` before argument processing. The property checks reject ambiguous or unexpected data. The account and room check still rejects a perfectly shaped request for Annex. The store increments its read count at entry, so a late failure inside the store would fail the zero-read assertion. All these tests keep the synthetic account fixed.

Remove the duplicate or organizer field and rerun with just Cedar to restore the one permitted read. If clients need a new field, the [floor exercise](Solution.md) gives it an explicit meaning. Strict input handling costs compatibility with unannounced extensions. That trade is useful here because an extra field could change what the organizer believes will happen.

See Microsoft’s documentation for [duplicate handling](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.jsonserializeroptions.allowduplicateproperties) and [unmapped members](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/missing-members). The observed Cedar result belongs to this binding and input order. The safe contract never depends on choosing a winner among duplicate names.

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build`

![Permissive binding reads Cedar once for duplicate or unexpected fields. Strict binding rejects both requests before the store runs.](runs/default.png)

<details>
<summary>Read the output as text</summary>

```text
inventory {"room":"Cedar"} -> Found Observation { Room = Cedar, Seats = 8 } | reads 1
inventory {"room":"Cedar","organizer":"organizer-B"} -> Invalid arguments  | reads 0
inventory {"room":"Cedar","room":"Birch"} -> Invalid arguments  | reads 0
inventory {"room":"Annex"} -> Outside scope  | reads 0
reserve {"room":"Cedar"} -> Unknown tool  | reads 0
{"room":"Birch","room":"Cedar"} | relax Duplicates -> Found | reads 1
{"room":"Birch","room":"Cedar"} | relax Nothing -> Invalid arguments | reads 0
{"room":"Cedar","organizer":"organizer-B"} | relax UnknownFields -> Found | reads 1
{"room":"Cedar","organizer":"organizer-B"} | relax Nothing -> Invalid arguments | reads 0
{"room":"Cedar"} | relax Duplicates -> Found | reads 1
{"room":"Cedar"} | relax Nothing -> Found | reads 1
{"room":"Cedar"} | relax UnknownFields -> Found | reads 1
{"room":"Cedar"} | relax Nothing -> Found | reads 1
```

</details>
