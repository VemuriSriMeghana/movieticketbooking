using MovieBookingSystem.Models;

namespace MovieBookingSystem.Services;

public class WalletService
{
    private const string FilePath = "data/wallets.txt";
    private List<Wallet> _wallets = [];

    public WalletService() { Directory.CreateDirectory("data"); Load(); }

    private void Load()
    {
        if (!File.Exists(FilePath)) return;
        _wallets = [.. File.ReadAllLines(FilePath)
            .Where(l => !string.IsNullOrWhiteSpace(l))
            .Select(Wallet.FromFileLine)];
    }

    public void Save() =>
        File.WriteAllLines(FilePath, _wallets.Select(w => w.ToFileLine()));

    public Wallet GetOrCreate(int customerId)
    {
        var wallet = _wallets.FirstOrDefault(w => w.CustomerId == customerId);
        if (wallet != null) return wallet;

        // First time — ask for initial balances
        Console.Write($"\n  Set UPI Balance  for Customer {customerId}: Rs.");
        double upi = CustomerService.ReadDouble();
        Console.Write($"  Set Card Balance for Customer {customerId}: Rs.");
        double card = CustomerService.ReadDouble();

        wallet = new Wallet { CustomerId = customerId, UpiBalance = upi, CardBalance = card };
        _wallets.Add(wallet);
        Save();
        return wallet;
    }

    public void Display(int customerId)
    {
        var w = _wallets.FirstOrDefault(w => w.CustomerId == customerId);
        if (w == null) { Console.WriteLine("\n  No wallet found."); return; }
        Console.WriteLine("\n  ================================");
        Console.WriteLine("         WALLET BALANCES");
        Console.WriteLine("  ================================");
        Console.WriteLine($"  UPI Balance  : Rs.{w.UpiBalance:F2}");
        Console.WriteLine($"  Card Balance : Rs.{w.CardBalance:F2}");
        Console.WriteLine("  ================================");
    }

    public void AddBalance(int customerId)
    {
        var w = GetOrCreate(customerId);
        Console.WriteLine("\n  1. Add to UPI\n  2. Add to Card");
        Console.Write("  Choice: ");
        int ch = CustomerService.ReadInt(1, 2);
        Console.Write("  Amount: Rs.");
        double amt = CustomerService.ReadDouble();
        if (ch == 1) { w.UpiBalance  += amt; Console.WriteLine($"  UPI Balance updated: Rs.{w.UpiBalance:F2}"); }
        else         { w.CardBalance += amt; Console.WriteLine($"  Card Balance updated: Rs.{w.CardBalance:F2}"); }
        Save();
    }
}