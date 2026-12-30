using FodboldApi.Models;
using Microsoft.Data.Sqlite;

namespace FodboldApi.Repositories;

public class PlayersDbRepository : IPlayersRepository
{
    private readonly string _connectionString;

    public PlayersDbRepository(string connectionString)
    {
        _connectionString = connectionString;
        SQLitePCL.Batteries_V2.Init();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        // Kun en ny database får startdata. En tom tabel skal forblive tom.
        command.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = 'Players'";
        bool tableExists = Convert.ToInt32(command.ExecuteScalar()) > 0;
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Players (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Country TEXT NOT NULL,
                ShirtNumber INTEGER NOT NULL
            )
            """;
        command.ExecuteNonQuery();

        if (!tableExists)
        {
            Add(new Player { Name = "Harry Kane", Country = "England", ShirtNumber = 9 });
            Add(new Player { Name = "Erling Haaland", Country = "Norge", ShirtNumber = 9 });
            Add(new Player { Name = "Lamine Yamal", Country = "Spanien", ShirtNumber = 10 });
            Add(new Player { Name = "Luis Diaz", Country = "Colombia", ShirtNumber = 7 });
        }
    }

    public List<Player> GetAll()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Name, Country, ShirtNumber FROM Players ORDER BY Id";
        using var reader = command.ExecuteReader();
        var players = new List<Player>();
        while (reader.Read())
        {
            players.Add(ReadPlayer(reader));
        }
        return players;
    }

    public Player? GetById(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Name, Country, ShirtNumber FROM Players WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return ReadPlayer(reader);
        }
        return null;
    }

    public Player Add(Player player)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Players (Name, Country, ShirtNumber)
            VALUES ($name, $country, $shirtNumber);
            SELECT last_insert_rowid();
            """;
        command.Parameters.AddWithValue("$name", player.Name);
        command.Parameters.AddWithValue("$country", player.Country);
        command.Parameters.AddWithValue("$shirtNumber", player.ShirtNumber);
        player.Id = Convert.ToInt32(command.ExecuteScalar());
        return player;
    }

    public Player? Delete(int id)
    {
        Player? player = GetById(id);
        if (player == null)
        {
            return null;
        }
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Players WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
        return player;
    }

    private static Player ReadPlayer(SqliteDataReader reader)
    {
        return new Player
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            Country = reader.GetString(2),
            ShirtNumber = reader.GetInt32(3)
        };
    }
}
