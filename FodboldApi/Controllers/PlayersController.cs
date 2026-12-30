using FodboldApi.Models;
using FodboldApi.Repositories;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace FodboldApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableCors("Webside")]
public class PlayersController : ControllerBase
{
    private readonly IPlayersRepository _repository;

    public PlayersController(IPlayersRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public ActionResult<List<Player>> GetAll()
    {
        return Ok(_repository.GetAll());
    }

    [HttpGet("{id:int}")]
    public ActionResult<Player> GetById(int id)
    {
        Player? player = _repository.GetById(id);
        if (player == null) return NotFound();
        return Ok(player);
    }

    [HttpPost]
    public ActionResult<Player> Add(Player player)
    {
        if (string.IsNullOrWhiteSpace(player.Name) ||
            string.IsNullOrWhiteSpace(player.Country) || player.ShirtNumber <= 0)
        {
            return BadRequest("Navn og land skal udfyldes, og trøjenummer skal være positivt.");
        }

        Player added = _repository.Add(player);
        return CreatedAtAction(nameof(GetById), new { id = added.Id }, added);
    }

    [HttpDelete("{id:int}")]
    public ActionResult<Player> Delete(int id)
    {
        Player? deleted = _repository.Delete(id);
        if (deleted == null) return NotFound();
        return Ok(deleted);
    }
}
