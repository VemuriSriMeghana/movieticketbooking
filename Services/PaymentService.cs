using MovieBookingSystem.Models;
using MovieBookingSystem.Exceptions;

namespace MovieBookingSystem.Services;

public class PaymentService(WalletService walletService)
{
    private readonly WalletService _ws = walletService;

    // Returns payment mode used ("UPI" or "Card")
    public string ProcessPayment(int customerId, double amount)
    {
        var w = _ws.GetOrCreate(customerId);
        Console.WriteLine("\n  ── SELECT PAYMENT MODE ──");
        Console.WriteLine($"  1. UPI   (Balance: Rs.{w.UpiBalance:F2})");
        Console.WriteLine($"  2. Card  (Balance: Rs.{w.CardBalance:F2})");
        Console.Write("  Choice: ");
        int choice = CustomerService.ReadInt(1, 2);
        return choice == 1
            ? Attempt(w, amount, "UPI", customerId)
            : Attempt(w, amount, "Card", customerId);
    }

    private string Attempt(Wallet w, double amount, string method, int customerId)
    {
        double balance = method == "UPI" ? w.UpiBalance : w.CardBalance;

        if (balance >= amount)
        {
            Deduct(w, amount, method);
            _ws.Save();
            Console.WriteLine($"\n  Payment successful! Rs.{amount:F2} deducted from {method}.");
            Console.WriteLine($"  Updated {method} Balance: Rs.{(method == "UPI" ? w.UpiBalance : w.CardBalance):F2}");
            return method;
        }

        // Insufficient balance
        Console.WriteLine($"\n  [!] Insufficient {method} Balance.");
        Console.WriteLine($"      Required : Rs.{amount:F2}");
        Console.WriteLine($"      Available: Rs.{balance:F2}");
        Console.WriteLine("\n  1. Choose Card");
        Console.WriteLine("  2. Add Balance");
        Console.WriteLine("  3. Cancel Booking");
        Console.Write("  Choice: ");
        int opt = CustomerService.ReadInt(1, 3);

        if (opt == 1) return Attempt(w, amount, method == "UPI" ? "Card" : "UPI", customerId);
        if (opt == 2)
        {
            Console.Write($"  Add to {method}: Rs.");
            double add = CustomerService.ReadDouble();
            if (method == "UPI") w.UpiBalance  += add;
            else                 w.CardBalance += add;
            _ws.Save();
            return Attempt(w, amount, method, customerId);
        }
        throw new PaymentFailedException("Booking cancelled by user.");
    }

    private static void Deduct(Wallet w, double amount, string method)
    {
        if (method == "UPI") w.UpiBalance  -= amount;
        else                 w.CardBalance -= amount;
    }
}