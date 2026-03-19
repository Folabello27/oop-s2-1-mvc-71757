using Microsoft.EntityFrameworkCore;
using oop_s2_1_mvc_71757.Data;

namespace oop_s2_1_mvc_71757.Services;

public class LoanService
{
    private readonly ApplicationDbContext _db;

    public LoanService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<bool> CanLoanBookAsync(int bookId)
    {
        return !await _db.Loans.AnyAsync(l => l.BookId == bookId && l.ReturnedDate == null);
    }

    public async Task MarkReturnedAsync(int loanId, DateTime returnedDate)
    {
        var loan = await _db.Loans.Include(l => l.Book).FirstOrDefaultAsync(l => l.Id == loanId);
        if (loan == null)
        {
            return;
        }

        loan.ReturnedDate = returnedDate;
        if (loan.Book != null)
        {
            loan.Book.IsAvailable = true;
        }

        await _db.SaveChangesAsync();
    }

    public static bool IsOverdue(DateTime dueDate, DateTime? returnedDate, DateTime today)
    {
        return returnedDate == null && dueDate.Date < today.Date;
    }
}
