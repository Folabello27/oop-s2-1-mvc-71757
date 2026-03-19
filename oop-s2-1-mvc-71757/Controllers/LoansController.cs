using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using oop_s2_1_mvc_71757.Data;
using oop_s2_1_mvc_71757.Models;
using oop_s2_1_mvc_71757.Services;
using oop_s2_1_mvc_71757.ViewModels;

namespace oop_s2_1_mvc_71757.Controllers;

[Authorize]
public class LoansController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly LoanService _loanService;

    public LoansController(ApplicationDbContext db, LoanService loanService)
    {
        _db = db;
        _loanService = loanService;
    }

    public async Task<IActionResult> Index(string? sort = null, string? order = null)
    {
        var query = _db.Loans
            .Include(l => l.Book)
            .Include(l => l.Member)
            .AsQueryable();

        var desc = string.Equals(order, "desc", StringComparison.OrdinalIgnoreCase);
        query = (sort ?? "loanDate").ToLowerInvariant() switch
        {
            "book" => desc ? query.OrderByDescending(l => l.Book!.Title) : query.OrderBy(l => l.Book!.Title),
            "member" => desc ? query.OrderByDescending(l => l.Member!.FullName) : query.OrderBy(l => l.Member!.FullName),
            "dueDate" => desc ? query.OrderByDescending(l => l.DueDate) : query.OrderBy(l => l.DueDate),
            "status" => desc
                ? query.OrderByDescending(l => l.ReturnedDate == null).ThenByDescending(l => l.DueDate)
                : query.OrderBy(l => l.ReturnedDate == null).ThenBy(l => l.DueDate),
            _ => desc ? query.OrderByDescending(l => l.LoanDate) : query.OrderBy(l => l.LoanDate)
        };

        var loans = await query.ToListAsync();

        ViewData["Sort"] = sort ?? "loanDate";
        ViewData["Order"] = order ?? "desc";
        return View(loans);
    }

    public async Task<IActionResult> Create()
    {
        var model = new LoanCreateViewModel
        {
            LoanDate = DateTime.Today,
            DueDate = DateTime.Today.AddDays(14),
            Members = await _db.Members
                .OrderBy(m => m.FullName)
                .Select(m => new SelectListItem { Value = m.Id.ToString(), Text = m.FullName })
                .ToListAsync(),
            Books = await _db.Books
                .Where(b => b.IsAvailable)
                .OrderBy(b => b.Title)
                .Select(b => new SelectListItem { Value = b.Id.ToString(), Text = $"{b.Title} ({b.Author})" })
                .ToListAsync()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LoanCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateListsAsync(model);
            return View(model);
        }

        if (!await _loanService.CanLoanBookAsync(model.BookId))
        {
            ModelState.AddModelError(nameof(model.BookId), "This book is already on an active loan.");
            await PopulateListsAsync(model);
            return View(model);
        }

        var loan = new Loan
        {
            BookId = model.BookId,
            MemberId = model.MemberId,
            LoanDate = model.LoanDate,
            DueDate = model.DueDate,
            ReturnedDate = null
        };

        var book = await _db.Books.FindAsync(model.BookId);
        if (book != null)
        {
            book.IsAvailable = false;
        }

        _db.Loans.Add(loan);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkReturned(int id)
    {
        await _loanService.MarkReturnedAsync(id, DateTime.Today);
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateListsAsync(LoanCreateViewModel model)
    {
        model.Members = await _db.Members
            .OrderBy(m => m.FullName)
            .Select(m => new SelectListItem { Value = m.Id.ToString(), Text = m.FullName })
            .ToListAsync();
        model.Books = await _db.Books
            .Where(b => b.IsAvailable)
            .OrderBy(b => b.Title)
            .Select(b => new SelectListItem { Value = b.Id.ToString(), Text = $"{b.Title} ({b.Author})" })
            .ToListAsync();
    }
}
