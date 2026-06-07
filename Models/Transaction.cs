namespace MovieBookingSystem.Models;

public class Transaction
{
    public string TransactionId { get; set; } = "";
    public int    CustomerId    { get; set; }
    public string TicketId      { get; set; } = "";
    public double Amount        { get; set; }
    public string PaymentMode   { get; set; } = "";
    public string Status        { get; set; } = "";  // SUCCESS / FAILED
    public string Timestamp     { get; set; } = "";

    public string ToFileLine() =>
        $"{TransactionId}|{CustomerId}|{TicketId}|{Amount:F2}|{PaymentMode}|{Status}|{Timestamp}";

    public static Transaction FromFileLine(string line)
    {
        var p = line.Split('|');
        return new Transaction
        {
            TransactionId = p[0],
            CustomerId    = int.Parse(p[1]),
            TicketId      = p[2],
            Amount        = double.Parse(p[3]),
            PaymentMode   = p[4],
            Status        = p[5],
            Timestamp     = p[6]
        };
    }
}