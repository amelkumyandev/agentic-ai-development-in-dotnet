# FrameworkRoute exercise solution

The comparison labeled `one read` changes the allowance.

```csharp
await Compare("one read", "We used the board in Cedar.", 1, false, new("Limit", 2, 2, 1));
```

The note consumes the only read. The next decision requests inventory and reaches the tool guard, which refuses before reading a record. Both routes finish with two decisions, two attempts and one read. The framework makes three client calls, including the final local stop response. Raising the limit to two permits inventory and restores the normal `Ask` case. These counts describe the pinned packages and this test client.
