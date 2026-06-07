using MovieBookingSystem.Exceptions;

namespace MovieBookingSystem.Services;

public class ShowService
{
    private const string FilePath = "data/shows.txt";

    private readonly List<string> _shows =
    [
        "10:00 AM", "2:00 PM", "6:00 PM", "10:00 PM"
    ];

    public ShowService()
    {
        Directory.CreateDirectory("data");
        if (!File.Exists(FilePath))
            File.WriteAllLines(FilePath, _shows);
        else
            _shows = [.. File.ReadAllLines(FilePath)
                .Where(l => !string.IsNullOrWhiteSpace(l))];
    }

    public List<string> GetAll() => _shows;

    public string Pick()
    {
        var shows = GetAll();
        Console.WriteLine("\n  ── SELECT SHOW TIME ─────────────────────");
        for (int i = 0; i < shows.Count; i++)
            Console.WriteLine($"  {i + 1}. {shows[i]}");
        Console.Write("  Select Show: ");
        int choice = CustomerService.ReadInt(1, shows.Count);
        string selected = shows[choice - 1];
        Console.WriteLine($"  Show loaded: {selected}");
        return selected;
    }
}