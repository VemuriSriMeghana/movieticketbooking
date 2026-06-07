using MovieBookingSystem.Models;

namespace MovieBookingSystem.Services;

public class TransactionService
{
    private const string FilePath = "data/transactions.txt";
    private static int _seq = 1;

    public TransactionService() => Directory.CreateDirectory("data");

    public void Save(int customerId, string ticketId,
                     double amount, string paymentMode, string status)
    {
        var txn = new Transaction
        {
            TransactionId = $"TXN-{DateTime.Now:yyyyMMdd}-{_seq++:D4}",
            CustomerId    = customerId,
            TicketId      = ticketId,
            Amount        = amount,
            PaymentMode   = paymentMode,
            Status        = status,
            Timestamp     = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        };
        File.AppendAllText(FilePath, txn.ToFileLine() + Environment.NewLine);
    }

    public void PrintHistory(int customerId)
    {
        if (!File.Exists(FilePath)) { Console.WriteLine("\n  No transactions found."); return; }
        var list = File.ReadAllLines(FilePath)
                       .Where(l => !string.IsNullOrWhiteSpace(l))
                       .Select(Transaction.FromFileLine)
                       .Where(t => t.CustomerId == customerId)
                       .ToList();

        if (list.Count == 0) { Console.WriteLine("\n  No transactions found."); return; }

        Console.WriteLine("\n  ── TRANSACTION HISTORY ──");
        Console.WriteLine($"  {"Txn ID",-22} {"Ticket ID",-22} {"Amount",10} {"Mode",-6} {"Status",-8} {"Time"}");
        Console.WriteLine("  " + new string('-', 90));
        foreach (var t in list)
            Console.WriteLine($"  {t.TransactionId,-22} {t.TicketId,-22} {"Rs." + t.Amount.ToString("F2"),10} {t.PaymentMode,-6} {t.Status,-8} {t.Timestamp}");
        Console.WriteLine("  " + new string('-', 90));
    }
}