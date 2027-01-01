# Did a stale replay mean the original move failed?

The service moves meeting D1 from Cedar to Birch, then loses the reply. The host resends the identical approved move M7. Why might the service now say the request is stale?

Run the checks from this project directory.

```sh
dotnet run -c Release
```

## Separate the calendar from the evidence

[Comparison.cs](Comparison.cs) runs the same lost-reply schedule twice against the [booking service](Program.cs). Each trial starts with D1 at version 7. The first write advances it to version 8. Both trials retain the version check. Only the second keeps a receipt associating the operation ID, the exact command and its outcome.

| After the reply is lost | Without receipts | With receipts |
| --- | --- | --- |
| Host’s initial observation | Unknown | Unknown |
| Lookup of M7 | Unknown | Committed |
| Identical M7 replay | Stale | Committed |
| Calendar and write count | Birch, version 8, one write | Birch, version 8, one write |

Without a receipt the service evaluates version 7 against version 8. That rejects the replay but cannot say who caused the version change. The first move actually succeeded. Treating the rejection as proof of its failure would mislead the organizer.

With a receipt the service recognizes the same command before checking the current version. It can return the earlier result without writing again. This second send is a diagnostic check. Once the lookup confirms M7, the normal host has enough evidence to finish without a replay.

## Change the fault and the command

When delivery fails before the service runs, there is no receipt even in the second design. The original host test keeps M8 paused. It reuses M7 only under the stated assumptions of continued authorization and support for an identical replay. A separate test gives Oak the first write. That makes an incoming M7 genuinely stale. Matching only the ID would introduce another error. A changed command could inherit the old approval result. The worked exercise tests this collision.

## Choose the guarantee

A version check is sufficient here to prevent a second write from an old version. A host that must explain the outcome of a particular attempt also needs durable evidence tied to that attempt. Receipts consume storage and require a retention policy covering the replay period. A missing record after expiry would leave the outcome unresolved again.

Each rerun creates a fresh serialized, in-memory service. The example assumes that a move and its receipt succeed together. It does not exercise crashes, persistence or concurrent writers.

[Project guide](README.md)    [Worked exercise](Solution.md)

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build`

![Without a receipt replay returns Stale. With a receipt it returns Committed. Both schedules write Birch exactly once.](runs/default.png)

<details>
<summary>Read the output as text</summary>

```text
None -> initial Committed, lookup Committed, final Birch 13:00, writes 1
BeforeDelivery -> initial Unknown, lookup Unknown, final Birch 13:00, writes 1
AfterCommit -> initial Unknown, lookup Committed, final Birch 13:00, writes 1
Receipts=0 | first Unknown | lookup Unknown | replay Stale | Birch v8 | writes=1
Receipts=1 | first Unknown | lookup Committed | replay Committed | Birch v8 | writes=1
Competing edit -> stale M7 rejected.
```

</details>
