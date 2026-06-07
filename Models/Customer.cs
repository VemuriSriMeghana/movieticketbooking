namespace MovieBookingSystem.Models;

public class Customer
{
    public int    Id    { get; set; }
    public string Name  { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";

    public string ToFileLine() =>
        $"{Id}|{Name}|{Email}|{Phone}";

    public static Customer FromFileLine(string line)
    {
        var p = line.Split('|');
        return new Customer
        {
            Id    = int.Parse(p[0]),
            Name  = p[1],
            Email = p[2],
            Phone = p[3]
        };
    }
}