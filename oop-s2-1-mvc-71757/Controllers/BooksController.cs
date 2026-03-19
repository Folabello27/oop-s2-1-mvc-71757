using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using oop_s2_1_mvc_71757.Data;
using oop_s2_1_mvc_71757.Models;
using oop_s2_1_mvc_71757.ViewModels;

namespace oop_s2_1_mvc_71757.Controllers;

[Authorize]
public class BooksController : Controller
{
    private readonly ApplicationDbContext _db;
    private static readonly string[] DefaultCategories =
    {
        "Fiction", "Non-Fiction", "Science", "History", "Fantasy", "Mystery", "Biography"
    };

    public BooksController(ApplicationDbContext db)
    {
        _db = db;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index(string? search, string? category, string availability = "All", string? sort = null, string? order = null)
    {
        var query = _db.Books.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(b => b.Title.Contains(search) || b.Author.Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(category) && category != "All")
        {
            query = query.Where(b => b.Category == category);
        }

        if (availability == "Available")
        {
            query = query.Where(b => b.IsAvailable);
        }
        else if (availability == "OnLoan")
        {
            query = query.Where(b => !b.IsAvailable);
        }

        var categories = await _db.Books
            .Select(b => b.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();

        var sorted = ApplyBookSort(query, sort, order);

        var model = new BookIndexViewModel
        {
            Books = await sorted.ToListAsync(),
            Search = search,
            Category = category,
            Availability = availability,
            Categories = categories
        };

        ViewData["Sort"] = sort ?? "title";
        ViewData["Order"] = order ?? "asc";
        return View(model);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book == null)
        {
            return NotFound();
        }

        return View(book);
    }

    public IActionResult Create()
    {
        PopulateCategories(null).GetAwaiter().GetResult();
        return View(new Book());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Book book)
    {
        if (!ModelState.IsValid)
        {
            await PopulateCategories(book.Category);
            return View(book);
        }

        _db.Books.Add(book);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book == null)
        {
            return NotFound();
        }

        await PopulateCategories(book.Category);
        return View(book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Book book)
    {
        if (id != book.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            await PopulateCategories(book.Category);
            return View(book);
        }

        _db.Update(book);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book == null)
        {
            return NotFound();
        }

        return View(book);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book != null)
        {
            _db.Books.Remove(book);
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateCategories(string? selectedCategory)
    {
        var categories = await _db.Books
            .Select(b => b.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();

        if (categories.Count == 0)
        {
            categories = DefaultCategories.ToList();
        }

        if (!string.IsNullOrWhiteSpace(selectedCategory) && !categories.Contains(selectedCategory))
        {
            categories.Add(selectedCategory);
            categories = categories.OrderBy(c => c).ToList();
        }

        ViewBag.Categories = categories;
    }

    private static IQueryable<Book> ApplyBookSort(IQueryable<Book> query, string? sort, string? order)
    {
        var desc = string.Equals(order, "desc", StringComparison.OrdinalIgnoreCase);
        return (sort ?? "title").ToLowerInvariant() switch
        {
            "author" => desc ? query.OrderByDescending(b => b.Author) : query.OrderBy(b => b.Author),
            "category" => desc ? query.OrderByDescending(b => b.Category) : query.OrderBy(b => b.Category),
            "isbn" => desc ? query.OrderByDescending(b => b.Isbn) : query.OrderBy(b => b.Isbn),
            "availability" => desc ? query.OrderByDescending(b => b.IsAvailable) : query.OrderBy(b => b.IsAvailable),
            _ => desc ? query.OrderByDescending(b => b.Title) : query.OrderBy(b => b.Title)
        };
    }
}
