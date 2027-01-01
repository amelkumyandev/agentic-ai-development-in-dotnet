# Chapter 19. What a correct outcome costs

[Open AgentLoad source](Program.cs)    [Project file](AgentLoad.csproj)

Run `dotnet run -c Release` in this directory. All three requests, completion times, labels and prices are synthetic. The program performs accounting only. These numbers provide no evidence about which design runs faster or costs less in production.

Each fixed-route call costs (100 × 1 + 10 × 2) / 1,000 = 0.12 fictional credits. Two successful calls and two attempts for the timed-out request cost 0.48 in total. Dividing by two correct outcomes gives 0.24 per correct outcome. The adaptive fixture yields 0.18. The maximum elapsed time includes timeouts and abandonment. With no correct outcome, the unit cost is undefined.

Every run starts from the same schedule. **Exercise** Add another retry to request C on the fixed route. Predict the new total, then update the expected checks for both the fixed and no-success fixtures.

[Compare the two approaches](Comparison.md)    [Check your solution](Solution.md)

[All chapter projects](../../README.md)    [Next chapter. Release the scheduling assistant](../20-ReviewDesk/)
