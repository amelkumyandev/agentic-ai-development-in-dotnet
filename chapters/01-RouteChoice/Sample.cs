enum Board { None, Digital, Whiteboard }

sealed record Room(string Id, int Seats, Board Board,
    TimeOnly Start, TimeOnly End, int Metres);

static class Sample
{
    public static Room[] Rooms =>
    [
        new("Ash",   4, Board.Digital,    new(12, 30), new(14, 0), 10),
        new("Cedar", 8, Board.Whiteboard, new(12, 30), new(13, 0), 25),
        new("Birch", 8, Board.Digital,    new(13,  0), new(14, 0), 35),
        new("Elm",   8, Board.Digital,    new(13, 30), new(14, 0), 15)
    ];

    public static Window Common => new(new(12, 30), new(14, 0));
}
