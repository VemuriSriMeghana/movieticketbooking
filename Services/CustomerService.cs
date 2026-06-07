using MovieBookingSystem.Models;
using MovieBookingSystem.Exceptions;

namespace MovieBookingSystem.Services;

public class CustomerService
{
    private const string FilePath = "data/customers.txt";
    private List<Customer> _customers = [];

    public Customer? CurrentCustomer { get; private set; }

    public CustomerService() { Directory.CreateDirectory("data"); Load(); }

    private void Load()
    {
        if (!File.Exists(FilePath)) return;
        _customers = [.. File.ReadAllLines(FilePath)
            .Where(l => !string.IsNullOrWhiteSpace(l))
            .Select(Customer.FromFileLine)];
    }

    public void Save() =>
        File.WriteAllLines(FilePath, _customers.Select(c => c.ToFileLine()));

    public Customer GetById(int id) =>
        _customers.FirstOrDefault(c => c.Id == id)
        ?? throw new CustomerNotFoundException(id);

    public List<Customer> GetAll() => _customers;

    public void Register()
    {
        var c = new Customer { Id = _customers.Count + 1 };
        Console.Write("\n  Enter Name   : "); c.Name  = Console.ReadLine()!.Trim();
        Console.Write("  Enter Email  : "); c.Email = Console.ReadLine()!.Trim();
        Console.Write("  Enter Phone  : "); c.Phone = Console.ReadLine()!.Trim();
        _customers.Add(c);
        Save();
        Console.WriteLine($"\n  Customer registered. ID: {c.Id}");
    }

    public bool Login()
    {
        if (_customers.Count == 0)
        {
            Console.WriteLine("\n  No customers found. Please register first.");
            return false;
        }
        Console.WriteLine();
        Console.WriteLine("  " + new string('-', 48));
        Console.WriteLine($"  {"ID",-5} {"Name",-22} {"Phone"}");
        Console.WriteLine("  " + new string('-', 48));
        foreach (var c in _customers)
            Console.WriteLine($"  {c.Id,-5} {c.Name,-22} {c.Phone}");
        Console.WriteLine("  " + new string('-', 48));
        Console.Write("\n  Enter Customer ID: ");
        int id = ReadInt(1, int.MaxValue);
        try
        {
            CurrentCustomer = GetById(id);
            Console.WriteLine($"\n  Welcome back, {CurrentCustomer.Name}!");
            return true;
        }
        catch (CustomerNotFoundException ex)
        {
            Console.WriteLine($"\n  [ERROR] {ex.Message}");
            return false;
        }
    }

    public void Logout() { CurrentCustomer = null; }

    public static int ReadInt(int min, int max)
    {
        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out int v) && v >= min && v <= max) return v;
            Console.Write($"  Enter a number ({min}-{max}): ");
        }
    }

    public static double ReadDouble()
    {
        while (true)
        {
            if (double.TryParse(Console.ReadLine(), out double v) && v >= 0) return v;
            Console.Write("  Enter a valid amount: ");
        }
    }
}