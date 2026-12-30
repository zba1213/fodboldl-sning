namespace FodboldApi.Models;

public class Player
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Country { get; set; } = "";
    public int ShirtNumber { get; set; }

    public override string ToString()
    {
        return $"{Id}: {Name}, {Country}, nummer {ShirtNumber}";
    }
}
