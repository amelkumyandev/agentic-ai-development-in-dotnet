internal static class Starter
{
    public static void Run()
    {
        Check(6, Board.Digital, "Birch at 13:00");
        Check(9, Board.Digital, "No matching room");
        Check(6, null, "Which kind of board?");
    }

    static void Check(int people, Board? board, string expected)
    {
        string result = Choose(Sample.Rooms, people, board);
        if (result != expected)
            throw new InvalidOperationException(result);
        string label = board?.ToString() ?? "?";
        Console.WriteLine($"{people} | {label} -> {result}");
    }

    static string Choose(Room[] rooms, int people, Board? board)
    {
        if (board is null)
            return "Which kind of board?";

        Room? first = rooms
            .Where(r => r.Seats >= people && r.Board == board)
            .OrderBy(r => r.Start)
            .FirstOrDefault();

        return first is null ? "No matching room"
            : $"{first.Id} at {first.Start:HH:mm}";
    }
}
