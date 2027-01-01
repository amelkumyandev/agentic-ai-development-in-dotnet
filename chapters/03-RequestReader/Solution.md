# Accept one dated UTC slot

Try this in a separate copy. Start with the strict date policy selected in [WindowReader.cs](WindowReader.cs). It accepts a local clock request with both date and zone omitted. A date without a zone asks for a zone. A zone without a date asks for a date. Supplying both stops with `Date unsupported`.

Now allow exactly one pair. The complete method is in [WindowReader.CheckDate](WindowReader.cs) under `Variant.UtcDate`. It checks the presence of each member first. Where both exist it requires two JSON strings. It compares the date with `2026-12-30` and the zone with `UTC` before it lets the usual field and domain checks continue. A wrong date stops before examining the zone value. A missing zone takes precedence over an out-of-range date.

```sh
dotnet run -c Release -- dates
```

| Input | Original | With one authorized fixture date |
| --- | --- | --- |
| Neither member | Search | Search |
| Date alone | Ask for zone | Ask for zone |
| Zone alone | Ask for date | Ask for date |
| Both, matching | Date unsupported | Search |
| Following day | Date unsupported | Date outside inventory |
| Matching date with PST | Date unsupported | Ask for zone |

Here `Search` is the proposed next step. [The date study](BoundaryCases.cs) checks the presence of a query and never dispatches it. The [pipeline study](Exchange.cs) counts inventory calls separately. A second date would require carrying the date through the query, inventory and independent confirmation. Discarding it after validation would make two meetings at the same hour indistinguishable.

To expose that bug, change the accepted date to 2026-12-31 in the implementation only. The matched and next-day cases should now disagree with the requirements. Restore 2026-12-30, rebuild and rerun all modes.
