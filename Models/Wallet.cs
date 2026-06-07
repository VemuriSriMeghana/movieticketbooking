namespace MovieBookingSystem.Models;

public class Wallet
{
    public int    CustomerId  { get; set; }
    public double UpiBalance  { get; set; }
    public double CardBalance { get; set; }

    public string ToFileLine() =>
        $"{CustomerId}|{UpiBalance:F2}|{CardBalance:F2}";

    public static Wallet FromFileLine(string line)
    {
        var p = line.Split('|');
        return new Wallet
        {
            CustomerId  = int.Parse(p[0]),
            UpiBalance  = double.Parse(p[1]),
            CardBalance = double.Parse(p[2])
        };
    }
}