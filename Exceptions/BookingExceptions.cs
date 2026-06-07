namespace MovieBookingSystem.Exceptions;

public class CustomerNotFoundException(int id)
    : Exception($"Customer with ID {id} not found.");

public class MovieNotFoundException(string name)
    : Exception($"Movie '{name}' not found.");

public class TheaterNotFoundException(string name)
    : Exception($"Theater '{name}' not found.");

public class ShowNotFoundException(string time)
    : Exception($"Show '{time}' not found.");

public class SeatAlreadyBookedException(string seatId)
    : Exception($"Seat {seatId} is already booked. Please select another seat.");

public class InsufficientBalanceException(string method, double required, double available)
    : Exception($"Insufficient {method} balance. Required: Rs.{required:F2}, Available: Rs.{available:F2}");

public class PaymentFailedException(string reason)
    : Exception($"Payment failed: {reason}");