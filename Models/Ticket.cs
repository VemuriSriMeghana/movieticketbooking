namespace MovieBookingSystem.Models;

public class Ticket
{
    public string TicketId     { get; set; } = "";
    public int    CustomerId   { get; set; }
    public string CustomerName { get; set; } = "";
    public string Movie        { get; set; } = "";
    public string Theater      { get; set; } = "";
    public string ShowTime     { get; set; } = "";
    public string Seats        { get; set; } = "";   // "R1,R3,R4"
    public string Category     { get; set; } = "";
    public double Amount       { get; set; }
    public string PaymentMode  { get; set; } = "";
    public string Timestamp    { get; set; } = "";

    public string ToFileLine() =>
        $"{TicketId}|{CustomerId}|{CustomerName}|{Movie}|{Theater}|" +
        $"{ShowTime}|{Seats}|{Category}|{Amount:F2}|{PaymentMode}|{Timestamp}";

    public static Ticket FromFileLine(string line)
    {
        var p = line.Split('|');
        return new Ticket
        {
            TicketId     = p[0],
            CustomerId   = int.Parse(p[1]),
            CustomerName = p[2],
            Movie        = p[3],
            Theater      = p[4],
            ShowTime     = p[5],
            Seats        = p[6],
            Category     = p[7],
            Amount       = double.Parse(p[8]),
            PaymentMode  = p[9],
            Timestamp    = p[10]
        };
    }

    public void Print()
    {
        Console.WriteLine();
        Console.WriteLine("  ================================");
        Console.WriteLine("          MOVIE TICKET");
        Console.WriteLine("  ================================");
        Console.WriteLine($"  Ticket ID  : {TicketId}");
        Console.WriteLine($"  Customer   : {CustomerName}");
        Console.WriteLine($"  Movie      : {Movie}");
        Console.WriteLine($"  Theater    : {Theater}");
        Console.WriteLine($"  Show       : {ShowTime}");
        Console.WriteLine($"  Seats      : {Seats}");
        Console.WriteLine($"  Category   : {Category}");
        Console.WriteLine($"  Amount     : Rs.{Amount:F2}");
        Console.WriteLine($"  Payment    : {PaymentMode}");
        Console.WriteLine($"  Date/Time  : {Timestamp}");
        Console.WriteLine("  ================================");
    }
}