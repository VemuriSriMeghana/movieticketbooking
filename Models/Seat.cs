namespace MovieBookingSystem.Models;

public class Seat
{
    public string Movie    { get; set; } = "";
    public string Theater  { get; set; } = "";
    public string ShowTime { get; set; } = "";
    public string Category { get; set; } = "";  // R / E / C
    public string SeatId   { get; set; } = "";  // R1..R10, E1..E10, C1..C10
    public bool   IsBooked { get; set; }

    public string ToFileLine() =>
        $"{Movie}|{Theater}|{ShowTime}|{Category}|{SeatId}|{(IsBooked ? 1 : 0)}";

    public static Seat FromFileLine(string line)
    {
        var p = line.Split('|');
        return new Seat
        {
            Movie    = p[0],
            Theater  = p[1],
            ShowTime = p[2],
            Category = p[3],
            SeatId   = p[4],
            IsBooked = p[5] == "1"
        };
    }
}