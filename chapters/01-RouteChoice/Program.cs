Room[] available =
[
    new("Ash",   new(12, 30), 4, Board.Digital, 10),
    new("Cedar", new(12, 30), 8, Board.Whiteboard, 25),
    new("Birch", new(13,  0), 8, Board.Digital, 35),
    new("Elm",   new(13, 30), 8, Board.Digital, 15)
];

Check("a digital board", 6, Board.Digital, "Birch at 13:00");
Check("a board", 6, null, "Which kind of board?");
Check("the board we used", 6, null, "Which kind of board?");
Check("a digital board", 9, Board.Digital, "No matching room");
Check("a whiteboard", 6, Board.Whiteboard, "Cedar at 12:30");

void Check(string words, int attendees, Board? confirmed, string expected)
{
    // The caller supplies a confirmed form field. Free text remains visible for clarification.
    string result = Choose(available, attendees, confirmed);
    if (result != expected)
        throw new InvalidOperationException($"Expected {expected}, received {result}.");
    Console.WriteLine($"{attendees} people | {words} -> {result}");
}

static string Choose(IEnumerable<Room> rooms, int attendees, Board? confirmed)
{
    if (confirmed is null)
        return "Which kind of board?";

    var match = rooms.Where(r => r.Seats >= attendees && r.Board == confirmed)
        .OrderBy(r => r.Start)
        .FirstOrDefault();

    return match is null ? "No matching room" :
        FormattableString.Invariant($"{match.Id} at {match.Start:HH:mm}");
}

enum Board { Digital, Whiteboard }
record Room(string Id, TimeOnly Start, int Seats, Board Board, int Metres);
