using MovieBookingSystem.Models;
using MovieBookingSystem.Exceptions;

namespace MovieBookingSystem.Services;

public class TicketService
{
    private const string FilePath = "data/tickets.txt";

    private static readonly Dictionary<string, int> Prices = new()
        { ["R"] = 400, ["E"] = 250, ["C"] = 150 };

    private static int _seq = 1001;

    private readonly CustomerService    _cs;
    private readonly MovieService       _ms;
    private readonly TheaterService     _ts;
    private readonly ShowService        _ss;
    private readonly SeatService        _seats;
    private readonly PaymentService     _ps;
    private readonly TransactionService _txns;

    public TicketService(CustomerService cs, MovieService ms, TheaterService ts,
                         ShowService ss, SeatService seats,
                         PaymentService ps, TransactionService txns)
    {
        _cs = cs; _ms = ms; _ts = ts; _ss = ss;
        _seats = seats; _ps = ps; _txns = txns;
        Directory.CreateDirectory("data");
    }

    // ── Book Ticket (all 12 steps) ─────────────────────────────────────────
    public void BookTicket()
    {
        var customer = _cs.CurrentCustomer!;

        // STEP 1 – Movie
        string movie = _ms.Pick();

        // STEP 2 – Theater
        string theater = _ts.Pick();

        // STEP 3 – Show
        string show = _ss.Pick();

        // STEP 4 – Category
        Console.WriteLine("\n  ── SELECT SEAT CATEGORY ──");
        Console.WriteLine("  1. Recliner   (Rs.400)");
        Console.WriteLine("  2. Exclusive  (Rs.250)");
        Console.WriteLine("  3. Classic    (Rs.150)");
        Console.Write("  Select Category: ");
        int catChoice = CustomerService.ReadInt(1, 3);
        string cat      = catChoice switch { 1 => "R", 2 => "E", _ => "C" };
        string catLabel = catChoice switch { 1 => "Recliner", 2 => "Exclusive", _ => "Classic" };

        // STEP 5 – Display seats & select
        _seats.DisplaySeats(movie, theater, show, cat);
        Console.Write("  How many seats? ");
        int count = CustomerService.ReadInt(1, 10);

        List<string> selectedSeats = [];
        for (int i = 0; i < count; i++)
        {
            while (true)
            {
                Console.Write($"  Enter Seat {i + 1} (e.g. {cat}1): ");
                string input = Console.ReadLine()!.Trim().ToUpper();

                if (selectedSeats.Contains(input))
                {
                    Console.WriteLine($"  [!] {input} already selected in this booking.");
                    continue;
                }

                try
                {
                    if (_seats.IsBooked(movie, theater, show, cat, input))
                        throw new SeatAlreadyBookedException(input);

                    selectedSeats.Add(input);
                    Console.WriteLine($"  {input} added.");
                    break;
                }
                catch (SeatAlreadyBookedException ex)
                {
                    Console.WriteLine($"  [!] {ex.Message}");
                }
            }
        }

        // STEP 6 – Calculate amount
        double amount = Prices[cat] * count;
        Console.WriteLine($"\n  ── BOOKING SUMMARY ──");
        Console.WriteLine($"  Movie    : {movie}");
        Console.WriteLine($"  Theater  : {theater}");
        Console.WriteLine($"  Show     : {show}");
        Console.WriteLine($"  Seats    : {string.Join(", ", selectedSeats)}");
        Console.WriteLine($"  Category : {catLabel}  x  {count}  =  Rs.{amount:F2}");
        Console.WriteLine($"  Total    : Rs.{amount:F2}");

        // STEPS 7 & 8 – Payment
        string payMode;
        try
        {
            payMode = _ps.ProcessPayment(customer.Id, amount);
        }
        catch (PaymentFailedException ex)
        {
            Console.WriteLine($"\n  [!] {ex.Message}");
            _txns.Save(customer.Id, "N/A", amount, "N/A", "FAILED");
            return;
        }

        // Mark every seat booked
        foreach (var seat in selectedSeats)
            _seats.ValidateAndBook(movie, theater, show, cat, seat);

        // STEP 9 – Generate ticket
        string ticketId  = $"TKT-{DateTime.Now:yyyyMMdd}-{_seq++}";
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        var ticket = new Ticket
        {
            TicketId     = ticketId,
            CustomerId   = customer.Id,
            CustomerName = customer.Name,
            Movie        = movie,
            Theater      = theater,
            ShowTime     = show,
            Seats        = string.Join(",", selectedSeats),
            Category     = catLabel,
            Amount       = amount,
            PaymentMode  = payMode,
            Timestamp    = timestamp
        };

        // STEP 10 – Save records
        File.AppendAllText(FilePath, ticket.ToFileLine() + Environment.NewLine);
        _txns.Save(customer.Id, ticketId, amount, payMode, "SUCCESS");

        // STEP 11 – Display ticket
        ticket.Print();

        // STEP 12 – Return to menu sub-prompt
        Console.WriteLine("\n  ── WHAT NEXT? ──");
        Console.WriteLine("  1. Book Another Ticket");
        Console.WriteLine("  2. View My Tickets");
        Console.WriteLine("  3. Logout");
        Console.WriteLine("  4. Exit");
        Console.Write("  Choice: ");
        int next = CustomerService.ReadInt(1, 4);
        switch (next)
        {
            case 1: BookTicket(); break;
            case 2: ViewMyTickets(); break;
            case 3: _cs.Logout(); break;
            case 4: Environment.Exit(0); break;
        }
    }

    //  View My Tickets 
    public void ViewMyTickets()
    {
        if (!File.Exists(FilePath)) { Console.WriteLine("\n  No tickets found."); return; }
        var tickets = File.ReadAllLines(FilePath)
                         .Where(l => !string.IsNullOrWhiteSpace(l))
                         .Select(Ticket.FromFileLine)
                         .Where(t => t.CustomerId == _cs.CurrentCustomer!.Id)
                         .ToList();

        if (tickets.Count == 0) { Console.WriteLine("\n  You have no bookings yet."); return; }

        Console.WriteLine($"\n  You have {tickets.Count} booking(s):");
        foreach (var t in tickets) t.Print();
    }
}