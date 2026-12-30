using FodboldApi.Models;

namespace FodboldApi.Repositories;

public class PlayersRepository : IPlayersRepository
{
    private readonly List<Player> _players = new();
    private int _nextId = 1;

    public PlayersRepository()
    {
        Add(new Player { Name = "Harry Kane", Country = "England", ShirtNumber = 9 });
        Add(new Player { Name = "Erling Haaland", Country = "Norge", ShirtNumber = 9 });
        Add(new Player { Name = "Lamine Yamal", Country = "Spanien", ShirtNumber = 10 });
        Add(new Player { Name = "Luis Diaz", Country = "Colombia", ShirtNumber = 7 });
    }

    public List<Player> GetAll()
    {
        return new List<Player>(_players);
    }

    public Player? GetById(int id)
    {
        return _players.Find(player => player.Id == id);
    }

    public Player Add(Player player)
    {
        player.Id = _nextId;
        _nextId++;
        _players.Add(player);
        return player;
    }

    public Player? Delete(int id)
    {
        Player? player = GetById(id);
        if (player == null)
        {
            return null;
        }

        _players.Remove(player);
        return player;
    }
}
