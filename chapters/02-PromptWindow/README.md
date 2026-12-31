# Chapter 2. What a language model sees

[Open PromptWindow source](Program.cs)    [Project file](PromptWindow.csproj)

Budget a prompt with a deliberately small vocabulary. Each space-separated word has its array index as its token ID. This arithmetic exercise uses synthetic IDs and omits message framing. A real provider needs its own tokenizer and overhead rules.

## Run

From this directory, run

```shell
dotnet run -c Release
```

The first request spends eight input slots. Two slots for tool output and three for a reply bring the total to 13 of 14. The longer example is removed as a unit. The six required words remain.

## Failure check and reset

The last case reserves five of ten slots and stops because the required text alone needs six. Dropping the example still leaves too little space. Raise the allowance to eleven and the mandatory text fits. A failed assertion exits with a nonzero status.

Run the same command again. Every run rebuilds the in-memory examples.

## Exercise

Find the smallest window that accepts the mandatory text. Add checks for that size and one slot less. Predict when the optional two-word example returns.

[Check your solution](Solution.md)

[All chapter projects](../../README.md)    [Next chapter. From a chat response to a C# value](../03-RequestReader/)
