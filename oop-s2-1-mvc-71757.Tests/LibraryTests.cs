using Microsoft.EntityFrameworkCore;
using oop_s2_1_mvc_71757.Data;
using oop_s2_1_mvc_71757.Models;
using oop_s2_1_mvc_71757.Services;

namespace oop_s2_1_mvc_71757.Tests;

public class LibraryTests
{
    private static ApplicationDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task CannotLoanBookWithActiveLoan()
    {
        await using var db = CreateDbContext();
        var book = new Book { Title = "Test", Author = "Author", Isbn = "123", Category = "Fiction", IsAvailable = false };
        var member = new Member { FullName = "Member", Email = "m@test.com", Phone = "123-456-7890" };
        db.Books.Add(book);
        db.Members.Add(member);
        await db.SaveChangesAsync();

        db.Loans.Add(new Loan
        {
            BookId = book.Id,
            MemberId = member.Id,
            LoanDate = DateTime.Today.AddDays(-2),
            DueDate = DateTime.Today.AddDays(12),
            ReturnedDate = null
        });
        await db.SaveChangesAsync();

        var service = new LoanService(db);
        var canLoan = await service.CanLoanBookAsync(book.Id);

        Assert.False(canLoan);
    }

    [Fact]
    public async Task ReturnedLoanMakesBookAvailable()
    {
        await using var db = CreateDbContext();
        var book = new Book { Title = "Test", Author = "Author", Isbn = "123", Category = "Fiction", IsAvailable = false };
        var member = new Member { FullName = "Member", Email = "m@test.com", Phone = "123-456-7890" };
        db.Books.Add(book);
        db.Members.Add(member);
        await db.SaveChangesAsync();

        var loan = new Loan
        {
            BookId = book.Id,
            MemberId = member.Id,
            LoanDate = DateTime.Today.AddDays(-2),
            DueDate = DateTime.Today.AddDays(12),
            ReturnedDate = null
        };
        db.Loans.Add(loan);
        await db.SaveChangesAsync();

        var service = new LoanService(db);
        await service.MarkReturnedAsync(loan.Id, DateTime.Today);

        var updatedBook = await db.Books.FindAsync(book.Id);
        var updatedLoan = await db.Loans.FindAsync(loan.Id);

        Assert.True(updatedBook?.IsAvailable);
        Assert.NotNull(updatedLoan?.ReturnedDate);
    }

    [Fact]
    public async Task BookSearchReturnsMatches()
    {
        await using var db = CreateDbContext();
        db.Books.AddRange(
            new Book { Title = "C# Basics", Author = "Alice", Isbn = "111", Category = "Science" },
            new Book { Title = "History of Art", Author = "Bob", Isbn = "222", Category = "History" }
        );
        await db.SaveChangesAsync();

        var search = "C#";
        var results = await db.Books
            .Where(b => b.Title.Contains(search) || b.Author.Contains(search))
            .ToListAsync();

        Assert.Single(results);
        Assert.Equal("C# Basics", results[0].Title);
    }

    [Fact]
    public void OverdueLogicWorks()
    {
        var dueDate = DateTime.Today.AddDays(-1);
        var isOverdue = LoanService.IsOverdue(dueDate, null, DateTime.Today);

        Assert.True(isOverdue);
    }

    [Fact]
    public async Task AvailabilityFilterReturnsOnlyAvailable()
    {
        await using var db = CreateDbContext();
        db.Books.AddRange(
            new Book { Title = "Available", Author = "A", Isbn = "1", Category = "Fiction", IsAvailable = true },
            new Book { Title = "On Loan", Author = "B", Isbn = "2", Category = "Fiction", IsAvailable = false }
        );
        await db.SaveChangesAsync();

        var results = await db.Books.Where(b => b.IsAvailable).ToListAsync();

        Assert.Single(results);
        Assert.Equal("Available", results[0].Title);
    }
}
