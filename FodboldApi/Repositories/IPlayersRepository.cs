using FodboldApi.Models;

namespace FodboldApi.Repositories;

// Begge repositories skal have disse fire metoder.
public interface IPlayersRepository
{
    List<Player> GetAll();
    Player? GetById(int id);
    Player Add(Player player);
    Player? Delete(int id);
}
