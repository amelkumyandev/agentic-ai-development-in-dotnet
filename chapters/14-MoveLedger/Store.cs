using Microsoft.Data.Sqlite;

record Counts(int V, int Receipts, int Rows, int Ack, int Tries,
    int Seen, int Notes)
{
    public string Pair => $"{V}/{Notes}";
    public string Ratio => $"{Tries}/{Notes}";
}

static class Store
{
    public static SqliteConnection Open(string path, string name)
    {
        var settings = new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(path, name + ".db"),
            Pooling = false
        };
        var db = new SqliteConnection(settings.ToString());
        db.Open();
        return db;
    }

    public static int Write(this SqliteConnection db, string sql,
        SqliteTransaction? tx = null, string? id = null,
        string? room = null)
    {
        using var command = db.CreateCommand();
        command.CommandText = sql;
        command.Transaction = tx;
        if (id != null) command.Parameters.AddWithValue("$id", id);
        if (room != null) command.Parameters.AddWithValue("$room", room);
        return command.ExecuteNonQuery();
    }

    public static int Number(this SqliteConnection db, string sql)
    {
        using var command = db.CreateCommand();
        command.CommandText = sql;
        return checked((int)(long)command.ExecuteScalar()!);
    }

    public static void Create(string path)
    {
        using var db = Open(path, "ledger");
        db.Write("""
            CREATE TABLE Booking(Meeting TEXT PRIMARY KEY,
                Room TEXT, V INT);
            INSERT INTO Booking VALUES ('D1','Cedar',7);
            CREATE TABLE Receipt(Op TEXT PRIMARY KEY, Meeting TEXT,
                V INT, Room TEXT);
            CREATE TABLE Pending(Id TEXT PRIMARY KEY, Room TEXT, Sent INT);
            """);

        using var client = Open(path, "client");
        client.Write("""
            CREATE TABLE Attempt(Id TEXT NOT NULL CHECK(Id='M7:8'));
            CREATE TABLE Inbox(Id TEXT PRIMARY KEY);
            CREATE TABLE Reminder(Id TEXT NOT NULL,
                Room TEXT NOT NULL CHECK(Room='Birch'));
            """);
    }

    public static Counts Read(string path)
    {
        using var db = Open(path, "ledger");
        using var client = Open(path, "client");
        return new Counts(
            db.Number("""
                SELECT V FROM Booking WHERE Meeting='D1' AND
                 ((V=7 AND Room='Cedar') OR (V=8 AND Room='Birch'))
                """),
            db.Number("""
                SELECT count(*) FROM Receipt WHERE Op='M7' AND
                    Meeting='D1' AND V=8 AND Room='Birch'
                """),
            db.Number("""
                SELECT count(*) FROM Pending WHERE Id='M7:8'
                    AND Room='Birch'
                """),
            db.Number("SELECT count(*) FROM Pending WHERE Sent=1"),
            client.Number("SELECT count(*) FROM Attempt"),
            client.Number("SELECT count(*) FROM Inbox"),
            client.Number("SELECT count(*) FROM Reminder"));
    }
}
