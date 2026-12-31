const string explicitNote = "We used the digital board in Cedar.";
const string unclearNote = "We used the board in Cedar.";
const string misleadingNote = "Cedar had a digital board. We used the whiteboard in the corridor.";

Compare(explicitNote, "Digital", 1);
Compare(unclearNote, "Ask", 2);
Compare(misleadingNote, "Whiteboard", 1);
Check(unclearNote, "repeat", new("Repeated read", 2, 1));
Check(unclearNote, "guess", new("Unsupported", 2, 1));
Check(unclearNote, "extra", new("Read limit", 3, 2));
Check(explicitNote, "foreign", new("Denied", 1, 0));
Check(explicitNote, "correct", new("Digital", 3, 1));
Check(unclearNote, "correct", new("Turn limit", 3, 2));

static void Compare(string note, string answer, int expectedReads)
{
    var fixedStore = new Records(note);
    var conditionalStore = new Records(note);
    var fixedAnswer = Workflow(fixedStore, alwaysReadInventory: true);
    var conditionalAnswer = Workflow(conditionalStore, alwaysReadInventory: false);
    if (fixedAnswer != answer || conditionalAnswer != answer ||
        fixedStore.Reads != 2 || conditionalStore.Reads != expectedReads)
        throw new InvalidOperationException("Workflow mismatch.");

    Console.WriteLine($"{note} | fixed reads {fixedStore.Reads} | conditional reads {conditionalStore.Reads}");
    Check(note, "normal", new(answer, expectedReads + 1, expectedReads));
}

static string Workflow(Records records, bool alwaysReadInventory)
{
    var note = records.Read("note");
    string? answer = ConfirmedUse(note);
    if (alwaysReadInventory || answer is null)
        records.Read("inventory");
    return answer ?? "Ask";
}

static void Check(string note, string scenario, Outcome expected)
{
    Outcome result = Run(new Records(note), scenario);
    if (result != expected)
        throw new InvalidOperationException($"{scenario} expected {expected}, got {result}.");
    Console.WriteLine($"{scenario} -> {result}");
}

static Outcome Run(Records records, string scenario)
{
    var observations = new Dictionary<string, string>();
    for (int turn = 1; turn <= 3; turn++)
    {
        Step next = Script(scenario, turn, observations);
        Outcome Stop(string reason) => new(reason, turn, records.Reads);

        switch (next)
        {
            case Ask:
                return Stop("Ask");
            case Answer(var board):
                return Stop(ConfirmedUse(observations.GetValueOrDefault("note")) == board
                    ? board : "Unsupported");
            case Read(var series, var source):
                if (series != "S7")
                    return Stop("Denied");
                if (source is not ("note" or "inventory"))
                {
                    if (scenario == "correct" && turn == 1)
                        continue; // The invalid argument spends one turn and zero reads.
                    return Stop("Invalid argument");
                }
                if (records.Reads >= 2)
                    return Stop("Read limit");
                if (observations.ContainsKey(source))
                    return Stop("Repeated read");
                observations[source] = records.Read(source);
                break;
        }
    }
    return new("Turn limit", 3, records.Reads);
}

// The script can inspect only observations already returned to this run.
static Step Script(string scenario, int turn, IReadOnlyDictionary<string, string> observations)
{
    if (scenario == "foreign")
        return new Read("S8", "note");
    if (scenario == "correct" && turn == 1)
        return new Read("S7", "notes");
    if (!observations.TryGetValue("note", out var note))
        return new Read("S7", "note");
    if (scenario == "repeat")
        return new Read("S7", "note");
    if (scenario == "guess" || note == explicitNote)
        return new Answer("Digital");
    if (note == misleadingNote)
        return new Answer("Whiteboard");
    if (!observations.ContainsKey("inventory") || scenario == "extra")
        return new Read("S7", "inventory");
    return new Ask();
}

// A deliberately narrow evidence rule for the supplied sentences.
static string? ConfirmedUse(string? note) => note switch
{
    explicitNote => "Digital",
    misleadingNote => "Whiteboard",
    _ => null
};

abstract record Step;
record Read(string Series, string Source) : Step;
record Answer(string Board) : Step;
record Ask : Step;
record Outcome(string Decision, int Turns, int Reads);

// This fixture is bound to the organizer's series S7 on 2026-12-23.
sealed class Records(string note)
{
    public int Reads { get; private set; }

    public string Read(string source)
    {
        Reads++;
        return source switch
        {
            "note" => note,
            "inventory" => "Cedar had a digital board and a whiteboard.",
            _ => throw new ArgumentException("Unknown record.")
        };
    }
}
