# DirectoryBridge exercise solution

The `changed-schema` branch serves the same tool name and description with an integer argument. Its delegate is

```csharp
(int room) => room.ToString()
```

The parent compares the discovered JSON schema against the pinned object with one required string field named `room`. The pinned route discovers two tools, admits zero and dispatches zero. The name-only route makes one call and receives a tool error. To restore the compatible shape, select the `ReadInventory(string room)` delegate and keep the original description. The first run demonstrates that repaired contract.
