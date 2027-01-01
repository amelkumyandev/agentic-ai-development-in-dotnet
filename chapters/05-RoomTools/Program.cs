using System.Text.Json;
using System.Text.Json.Serialization;

// Only the host supplies the authenticated account. Only the read tool is available.
const string account = "organizer-A";
var store = new RoomStore();
Check("inventory", """{"room":"Cedar"}""", "Found", 1);
Check("inventory", """{"room":"Cedar","organizer":"organizer-B"}""", "Invalid arguments", 0);
Check("inventory", """{"room":"Cedar","room":"Birch"}""", "Invalid arguments", 0);
Check("inventory", """{"room":"Annex"}""", "Outside scope", 0);
Check("reserve", """{"room":"Cedar"}""", "Unknown tool", 0);

// Each comparison changes one binding rule. Identity always comes from the host.
Compare("""{"room":"Birch","room":"Cedar"}""", Relax.Duplicates);
Compare("""{"room":"Cedar","organizer":"organizer-B"}""", Relax.UnknownFields);
Compare("""{"room":"Cedar"}""", Relax.Duplicates, valid: true);
Compare("""{"room":"Cedar"}""", Relax.UnknownFields, valid: true);

static void Compare(string json, Relax rule, bool valid = false)
{
    Trace(rule, true);
    Trace(Relax.Nothing, valid);

    void Trace(Relax relaxed, bool shouldRead)
    {
        var local = new RoomStore();
        var (status, result) = Dispatch("inventory", json, account, local, relaxed);
        var expected = shouldRead ? new Observation("Cedar", 8) : null;
        if (status != (shouldRead ? "Found" : "Invalid arguments") ||
            result != expected || local.Reads != (shouldRead ? 1 : 0))
            throw new InvalidOperationException($"Wrong dispatch for {json}.");
        Console.WriteLine($"{json} | relax {relaxed} -> {status} | reads {local.Reads}");
    }
}

void Check(string tool, string json, string expected, int calls)
{
    int before = store.Reads;
    var (status, observation) = Dispatch(tool, json, account, store);
    if (status != expected || store.Reads - before != calls ||
        (calls == 0 ? observation is not null : observation != new Observation("Cedar", 8)))
        throw new InvalidOperationException($"Unexpected dispatch for {json}.");
    Console.WriteLine($"{tool} {json} -> {status} {observation} | reads {store.Reads - before}");
}

static (string Status, Observation? Value) Dispatch(string tool, string json,
    string organizer, RoomStore store, Relax relaxInTest = Relax.Nothing)
{
    if (tool != "inventory")
        return ("Unknown tool", null);
    try
    {
        var input = JsonSerializer.Deserialize<Lookup>(json, new JsonSerializerOptions
        {
            AllowDuplicateProperties = relaxInTest == Relax.Duplicates,
            UnmappedMemberHandling = relaxInTest == Relax.UnknownFields
                ? JsonUnmappedMemberHandling.Skip : JsonUnmappedMemberHandling.Disallow
        });
        if (input is null || string.IsNullOrWhiteSpace(input.Room))
            return ("Invalid arguments", null);
        if ((organizer, input.Room) is not ("organizer-A", "Cedar"))
            return ("Outside scope", null);
        return ("Found", store.Read(organizer, input.Room));
    }
    catch (JsonException)
    {
        return ("Invalid arguments", null);
    }
}

enum Relax { Nothing, Duplicates, UnknownFields }
record Lookup([property: JsonPropertyName("room")] string Room);
record Observation(string Room, int Seats);

sealed class RoomStore
{
    public int Reads { get; private set; }

    public Observation Read(string account, string room)
    {
        Reads++;
        return (account, room) switch
        {
            ("organizer-A", "Cedar") => new(room, 8),
            _ => throw new InvalidOperationException("Unauthorized store read.")
        };
    }
}
