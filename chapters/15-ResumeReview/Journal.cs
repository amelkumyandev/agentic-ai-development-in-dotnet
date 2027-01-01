using Microsoft.Data.Sqlite;
using System.Text.Json;

sealed class Journal(string folder)
{
    static Journal() => SQLitePCL.Batteries_V2.Init();

    SqliteConnection Open(string file)
    {
        var settings = new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(folder, file),
            Pooling = false
        };
        var db = new SqliteConnection(settings.ToString());
        db.Open();
        return db;
    }

    void Write<T>(string file, string sql, T value)
    {
        using var db = Open(file);
        using var command = db.CreateCommand();
        command.CommandText = sql;
        command.Parameters.AddWithValue("$body",
            JsonSerializer.Serialize(value));
        command.ExecuteNonQuery();
    }

    T[] Read<T>(string file, string sql) where T : class
    {
        using var db = Open(file);
        using var command = db.CreateCommand();
        command.CommandText = sql;
        using var rows = command.ExecuteReader();
        var values = new List<T>();
        while (rows.Read())
        {
            var item = JsonSerializer.Deserialize<T>(rows.GetString(0));
            values.Add(item ?? throw new InvalidDataException(file));
        }
        return values.ToArray();
    }

    public void Create()
    {
        using var local = Open("progress.db");
        using var booking = Open("booking.db");
        using var state = local.CreateCommand();
        using var ledger = booking.CreateCommand();
        state.CommandText = "CREATE TABLE State(Id INTEGER PRIMARY KEY," +
                            " Body TEXT NOT NULL)";
        ledger.CommandText = "CREATE TABLE Receipt(Body TEXT NOT NULL)";
        state.ExecuteNonQuery();
        ledger.ExecuteNonQuery();
    }

    public void Save(Checkpoint state) => Write("progress.db", """
        INSERT INTO State VALUES (1,$body)
        ON CONFLICT(Id) DO UPDATE SET Body=excluded.Body
        """, state);

    public void Append(Move move) => Write("booking.db",
        "INSERT INTO Receipt VALUES ($body)", move);

    public Checkpoint Load() =>
        Read<Checkpoint>("progress.db", "SELECT Body FROM State").Single();

    public Move[] Rows() =>
        Read<Move>("booking.db", "SELECT Body FROM Receipt ORDER BY rowid");
}

sealed class Trial : IDisposable
{
    readonly DirectoryInfo dir =
        Directory.CreateTempSubdirectory("ResumeReview-");
    public string Folder => dir.FullName;
    public Journal Data => new(Folder);

    public Trial() => Data.Create();
    public void Dispose() => dir.Delete(recursive: true);
}
