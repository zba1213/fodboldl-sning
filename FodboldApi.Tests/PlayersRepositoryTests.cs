using FodboldApi.Models;
using FodboldApi.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FodboldApi.Tests;

[TestClass]
public class PlayersRepositoryTests
{
    private IPlayersRepository _repository = null!;
    private string? _databaseFile;

    private void CreateRepository(bool database)
    {
        if (database)
        {
            _databaseFile = Path.Combine(Path.GetTempPath(), $"players-{Guid.NewGuid()}.db");
            _repository = new PlayersDbRepository($"Data Source={_databaseFile};Pooling=False");
        }
        else
        {
            _repository = new PlayersRepository();
        }
    }

    [TestCleanup]
    public void Cleanup()
    {
        if (_databaseFile != null) File.Delete(_databaseFile);
    }

    [DataTestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void GetAll_ReturnsFourPlayers(bool database)
    {
        CreateRepository(database);
        var players = _repository.GetAll();
        Assert.AreEqual(4, players.Count);
        CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, players.Select(p => p.Id).ToArray());
        CollectionAssert.AreEqual(new[] { "Harry Kane", "Erling Haaland", "Lamine Yamal", "Luis Diaz" },
            players.Select(p => p.Name).ToArray());
        CollectionAssert.AreEqual(new[] { "England", "Norge", "Spanien", "Colombia" },
            players.Select(p => p.Country).ToArray());
        CollectionAssert.AreEqual(new[] { 9, 9, 10, 7 }, players.Select(p => p.ShirtNumber).ToArray());
    }

    [DataTestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void GetById_FindsPlayer(bool database)
    {
        CreateRepository(database);
        Player? player = _repository.GetById(2);
        Assert.IsNotNull(player);
        Assert.AreEqual(2, player.Id);
        Assert.AreEqual("Erling Haaland", player.Name);
        Assert.AreEqual("Norge", player.Country);
        Assert.AreEqual(9, player.ShirtNumber);
    }

    [DataTestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void GetById_UnknownId_ReturnsNull(bool database)
    {
        CreateRepository(database);
        Assert.IsNull(_repository.GetById(999));
        Assert.IsNull(_repository.GetById(-1));
    }

    [DataTestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void Add_AssignsIdAndSavesAllProperties(bool database)
    {
        CreateRepository(database);
        Player added = _repository.Add(new Player
        {
            Id = 99, Name = "Test O'Neil", Country = "Danmark", ShirtNumber = 12
        });
        Assert.AreEqual(5, added.Id);
        Assert.AreEqual(5, _repository.GetAll().Count);
        Player? found = _repository.GetById(added.Id);
        Assert.IsNotNull(found);
        Assert.AreEqual(added.Name, found.Name);
        Assert.AreEqual(added.Country, found.Country);
        Assert.AreEqual(added.ShirtNumber, found.ShirtNumber);
        Assert.AreEqual(6, _repository.Add(new Player { Name = "Næste", Country = "Danmark", ShirtNumber = 1 }).Id);
    }

    [DataTestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void Delete_ReturnsDeletedPlayer(bool database)
    {
        CreateRepository(database);
        Player? deleted = _repository.Delete(1);
        Assert.IsNotNull(deleted);
        Assert.AreEqual(1, deleted.Id);
        Assert.AreEqual("Harry Kane", deleted.Name);
        Assert.IsNull(_repository.GetById(1));
        Assert.AreEqual(3, _repository.GetAll().Count);
        Assert.IsNotNull(_repository.GetById(2));
        Assert.IsNull(_repository.Delete(1));
    }

    [DataTestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void Delete_UnknownId_DoesNotChangeList(bool database)
    {
        CreateRepository(database);
        Assert.IsNull(_repository.Delete(999));
        Assert.AreEqual(4, _repository.GetAll().Count);
    }

    [DataTestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void DeleteAll_ThenAdd_DoesNotReuseId(bool database)
    {
        CreateRepository(database);
        foreach (Player player in _repository.GetAll()) _repository.Delete(player.Id);
        Assert.AreEqual(0, _repository.GetAll().Count);
        Assert.AreEqual(5, _repository.Add(new Player { Name = "Ny", Country = "Danmark", ShirtNumber = 8 }).Id);
    }

    [TestMethod]
    public void Database_KeepsChangesWhenRepositoryIsRecreated()
    {
        CreateRepository(true);
        _repository.Delete(1);
        _repository.Add(new Player { Name = "Ny", Country = "Danmark", ShirtNumber = 8 });
        var reopened = new PlayersDbRepository($"Data Source={_databaseFile};Pooling=False");
        Assert.IsNull(reopened.GetById(1));
        Assert.AreEqual("Ny", reopened.GetById(5)!.Name);
        Assert.AreEqual(4, reopened.GetAll().Count);
        foreach (Player player in reopened.GetAll()) reopened.Delete(player.Id);
        var empty = new PlayersDbRepository($"Data Source={_databaseFile};Pooling=False");
        Assert.AreEqual(0, empty.GetAll().Count);
    }

    [TestMethod]
    public void ToString_ContainsPlayerInformation()
    {
        var player = new Player { Id = 1, Name = "Harry Kane", Country = "England", ShirtNumber = 9 };
        Assert.AreEqual("1: Harry Kane, England, nummer 9", player.ToString());
    }
}
