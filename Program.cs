﻿using MovieBookingSystem.Services;

// Wire up all services
var customerService    = new CustomerService();
var walletService      = new WalletService();
var movieService       = new MovieService();
var theaterService     = new TheaterService();
var showService        = new ShowService();
var seatService        = new SeatService();
var paymentService     = new PaymentService(walletService);
var transactionService = new TransactionService();
var ticketService      = new TicketService(
    customerService, movieService, theaterService, showService,
    seatService, paymentService, transactionService);

// ── Startup Loop ───────────────────────────────────────────────────────────
bool running = true;
while (running)
{
    Console.Clear();
    Console.WriteLine("  ========================================");
    Console.WriteLine("      MOVIE TICKET BOOKING SYSTEM");
    Console.WriteLine("  ========================================");
    Console.WriteLine("  1. Register");
    Console.WriteLine("  2. Login");
    Console.WriteLine("  3. Exit");
    Console.WriteLine("  ========================================");
    Console.Write("  Choice: ");

    int startChoice = CustomerService.ReadInt(1, 3);

    if (startChoice == 3) { Console.WriteLine("\n  Goodbye!"); return; }

    if (startChoice == 1)
    {
        customerService.Register();
        walletService.GetOrCreate(customerService.GetAll().Count); // setup wallet
        Console.WriteLine("\n  Press any key to continue...");
        Console.ReadKey();
        continue;
    }

    // Login
    if (!customerService.Login())
    {
        Console.WriteLine("  Press any key to try again...");
        Console.ReadKey();
        continue;
    }

    // Ensure wallet exists for this customer
    walletService.GetOrCreate(customerService.CurrentCustomer!.Id);

    // ── Main Menu Loop ─────────────────────────────────────────────────────
    while (customerService.CurrentCustomer != null)
    {
        Console.WriteLine();
        Console.WriteLine("  ========================================");
        Console.WriteLine("      MOVIE TICKET BOOKING SYSTEM");
        Console.WriteLine($"      Hello, {customerService.CurrentCustomer.Name}");
        Console.WriteLine("  ========================================");
        Console.WriteLine("  1. Book Ticket");
        Console.WriteLine("  2. View My Tickets");
        Console.WriteLine("  3. View Wallet Balances");
        Console.WriteLine("  4. Add Balance");
        Console.WriteLine("  5. Transaction History");
        Console.WriteLine("  6. Logout");
        Console.WriteLine("  7. Exit");
        Console.WriteLine("  ========================================");
        Console.Write("  Choice: ");

        int choice = CustomerService.ReadInt(1, 7);
        int cid    = customerService.CurrentCustomer.Id;

        switch (choice)
        {
            case 1: ticketService.BookTicket();                 break;
            case 2: ticketService.ViewMyTickets();              break;
            case 3: walletService.Display(cid);                 break;
            case 4: walletService.AddBalance(cid);              break;
            case 5: transactionService.PrintHistory(cid);       break;
            case 6: customerService.Logout();
                    Console.WriteLine("  Logged out successfully."); break;
            case 7: Console.WriteLine("\n  Goodbye!"); return;
        }

        if (customerService.CurrentCustomer != null)
        {
            Console.WriteLine("\n  Press any key to continue...");
            Console.ReadKey();
        }
    }
}