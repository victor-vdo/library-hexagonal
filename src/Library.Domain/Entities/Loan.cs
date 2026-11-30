namespace Library.Domain.Entities;

public class Loan
{
    private const int LoanDurationDays = 7;

    public int Id { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    public int BookId { get; set; }
    public Book? Book { get; set; }

    public DateTime LoanDate { get; set; } = DateTime.Now;
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public bool Returned { get; set; }

    public static Loan Create(int userId, int bookId)
    {
        var now = DateTime.Now;
        return new Loan
        {
            UserId = userId,
            BookId = bookId,
            LoanDate = now,
            DueDate = now.AddDays(LoanDurationDays),
            Returned = false,
        };
    }

    public void Return()
    {
        Returned = true;
        ReturnDate = DateTime.Now;
    }

    public int DaysLate => Returned || DateTime.Now.Date <= DueDate.Date
        ? 0
        : (DateTime.Now.Date - DueDate.Date).Days;

    public string StatusMessage => Returned
        ? $"Returned on {ReturnDate:yyyy-MM-dd}"
        : DaysLate > 0
            ? $"Late by {DaysLate} day(s)"
            : "On time";
}
