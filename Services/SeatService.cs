using MovieBookingSystem.Models;
using MovieBookingSystem.Exceptions;

namespace MovieBookingSystem.Services;

public class SeatService
{
    private const string FilePath  = "data/seats.txt";
    private const int    SeatCount = 10;
    private List<Seat>   _seats    = [];

    public SeatService() { Directory.CreateDirectory("data"); Load(); }

    private void Load()
    {
        if (!File.Exists(FilePath)) return;
        _seats = [.. File.ReadAllLines(FilePath)
            .Where(l => !string.IsNullOrWhiteSpace(l))
            .Select(Seat.FromFileLine)];
    }

    private void Save() =>
        File.WriteAllLines(FilePath, _seats.Select(s => s.ToFileLine()));

    // Auto-seed 30 seats for a new movie/theater/show combination
    private void Seed(string movie, string theater, string show)
    {
        bool exists = _seats.Any(s =>
            s.Movie == movie && s.Theater == theater && s.ShowTime == show);
        if (exists) return;

        string[] cats = ["R", "E", "C"];
        foreach (var cat in cats)
            for (int i = 1; i <= SeatCount; i++)
                _seats.Add(new Seat
                {
                    Movie    = movie,
                    Theater  = theater,
                    ShowTime = show,
                    Category = cat,
                    SeatId   = $"{cat}{i}",
                    IsBooked = false
                });
        Save();
    }

    public void DisplaySeats(string movie, string theater, string show, string cat)
    {
        Seed(movie, theater, show);
        string label = cat switch { "R" => "Recliner", "E" => "Exclusive", _ => "Classic" };
        Console.WriteLine($"\n  ── {label} Seats ──");
        var seats = _seats.Where(s =>
            s.Movie == movie && s.Theater == theater &&
            s.ShowTime == show && s.Category == cat);
        foreach (var s in seats)
            Console.WriteLine($"  {s.SeatId,-6}  {(s.IsBooked ? "[BOOKED]   " : "[Available]")}");
        Console.WriteLine("  " + new string('-', 32));
    }

    public bool IsBooked(string movie, string theater, string show,
                         string cat, string seatId)
    {
        Seed(movie, theater, show);
        return _seats.Any(s =>
            s.Movie == movie && s.Theater == theater &&
            s.ShowTime == show && s.Category == cat &&
            s.SeatId == seatId && s.IsBooked);
    }

    public void ValidateAndBook(string movie, string theater, string show,
                                string cat, string seatId)
    {
        Seed(movie, theater, show);

        // Validate seat exists
        var seat = _seats.FirstOrDefault(s =>
            s.Movie == movie && s.Theater == theater &&
            s.ShowTime == show && s.Category == cat && s.SeatId == seatId)
            ?? throw new SeatAlreadyBookedException(seatId);

        // Validate not booked
        if (seat.IsBooked)
            throw new SeatAlreadyBookedException(seatId);

        seat.IsBooked = true;
        Save();
    }
}