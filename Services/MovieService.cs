using MovieBookingSystem.Exceptions;

namespace MovieBookingSystem.Services;

public class MovieService
{
    private const string FilePath = "data/movies.txt";

    private readonly List<string> _movies =
    [
        "OG", "Pushpa 2", "Salaar", "Devara"
    ];

    public MovieService()
    {
        Directory.CreateDirectory("data");
        if (!File.Exists(FilePath))
            File.WriteAllLines(FilePath, _movies);
        else
            _movies = [.. File.ReadAllLines(FilePath)
                .Where(l => !string.IsNullOrWhiteSpace(l))];
    }

    public List<string> GetAll() => _movies;

    public string GetByIndex(int index)
    {
        if (index < 0 || index >= _movies.Count)
            throw new MovieNotFoundException($"Index {index}");
        return _movies[index];
    }

    public string Pick()
    {
        var movies = GetAll();
        Console.WriteLine("\n  ── SELECT MOVIE ──");
        for (int i = 0; i < movies.Count; i++)
            Console.WriteLine($"  {i + 1}. {movies[i]}");
        Console.Write("  Select Movie: ");
        int choice = CustomerService.ReadInt(1, movies.Count);
        string selected = movies[choice - 1];
        Console.WriteLine($"  Movie loaded: {selected}");
        return selected;
    }
}