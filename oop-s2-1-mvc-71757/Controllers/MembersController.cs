using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using oop_s2_1_mvc_71757.Data;
using oop_s2_1_mvc_71757.Models;

namespace oop_s2_1_mvc_71757.Controllers;

[Authorize]
public class MembersController : Controller
{
    private readonly ApplicationDbContext _db;

    public MembersController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? sort = null, string? order = null)
    {
        var query = _db.Members.AsQueryable();
        var desc = string.Equals(order, "desc", StringComparison.OrdinalIgnoreCase);
        query = (sort ?? "name").ToLowerInvariant() switch
        {
            "email" => desc ? query.OrderByDescending(m => m.Email) : query.OrderBy(m => m.Email),
            "phone" => desc ? query.OrderByDescending(m => m.Phone) : query.OrderBy(m => m.Phone),
            _ => desc ? query.OrderByDescending(m => m.FullName) : query.OrderBy(m => m.FullName)
        };

        ViewData["Sort"] = sort ?? "name";
        ViewData["Order"] = order ?? "asc";
        return View(await query.ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var member = await _db.Members.FindAsync(id);
        if (member == null)
        {
            return NotFound();
        }

        return View(member);
    }

    public IActionResult Create()
    {
        return View(new Member());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Member member)
    {
        if (!ModelState.IsValid)
        {
            return View(member);
        }

        _db.Members.Add(member);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var member = await _db.Members.FindAsync(id);
        if (member == null)
        {
            return NotFound();
        }

        return View(member);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Member member)
    {
        if (id != member.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(member);
        }

        _db.Update(member);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var member = await _db.Members.FindAsync(id);
        if (member == null)
        {
            return NotFound();
        }

        return View(member);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var member = await _db.Members.FindAsync(id);
        if (member != null)
        {
            _db.Members.Remove(member);
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
