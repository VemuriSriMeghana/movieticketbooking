using MovieBookingSystem.Exceptions;

namespace MovieBookingSystem.Services;

public class TheaterService
{
    private const string FilePath = "data/theaters.txt";

    private readonly List<string> _theaters =
    [
        "PVR Hyderabad", "INOX Vijayawada", "AMB Hyderabad", "Asian Uppal"
    ];

    public TheaterService()
    {
        Directory.CreateDirectory("data");
        if (!File.Exists(FilePath))
            File.WriteAllLines(FilePath, _theaters);
        else
            _theaters = [.. File.ReadAllLines(FilePath)
                .Where(l => !string.IsNullOrWhiteSpace(l))];
    }

    public List<string> GetAll() => _theaters;

    public string Pick()
    {
        var theaters = GetAll();
        Console.WriteLine("\n  ── SELECT THEATER ──");
        for (int i = 0; i < theaters.Count; i++)
            Console.WriteLine($"  {i + 1}. {theaters[i]}");
        Console.Write("  Select Theater: ");
        int choice = CustomerService.ReadInt(1, theaters.Count);
        string selected = theaters[choice - 1];
        Console.WriteLine($"  Theater loaded: {selected}");
        return selected;
    }
}