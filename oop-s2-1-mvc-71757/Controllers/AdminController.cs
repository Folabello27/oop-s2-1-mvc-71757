using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using oop_s2_1_mvc_71757.ViewModels;

namespace oop_s2_1_mvc_71757.Controllers;

[Authorize(Roles = "Admin")]
[Route("Admin")]
public class AdminController : Controller
{
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<IdentityUser> _userManager;

    public AdminController(RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager)
    {
        _roleManager = roleManager;
        _userManager = userManager;
    }

    [HttpGet("Roles")]
    public IActionResult Roles(string? sort = null, string? order = null)
    {
        var query = _roleManager.Roles.AsQueryable();
        var desc = string.Equals(order, "desc", StringComparison.OrdinalIgnoreCase);
        query = (sort ?? "name").ToLowerInvariant() switch
        {
            "id" => desc ? query.OrderByDescending(r => r.Id) : query.OrderBy(r => r.Id),
            _ => desc ? query.OrderByDescending(r => r.Name) : query.OrderBy(r => r.Name)
        };

        var roles = query.ToList();
        ViewData["Sort"] = sort ?? "name";
        ViewData["Order"] = order ?? "asc";
        return View(roles);
    }

    [HttpPost("Roles/Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateRole(string roleName)
    {
        if (string.IsNullOrWhiteSpace(roleName))
        {
            ModelState.AddModelError(nameof(roleName), "Role name is required.");
            return View("Roles", _roleManager.Roles.ToList());
        }

        var exists = await _roleManager.RoleExistsAsync(roleName);
        if (!exists)
        {
            var result = await _roleManager.CreateAsync(new IdentityRole(roleName.Trim()));
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                ModelState.AddModelError(string.Empty, errors);
                return View("Roles", _roleManager.Roles.ToList());
            }
        }

        return RedirectToAction(nameof(Roles));
    }

    [HttpPost("Roles/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteRole(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return RedirectToAction(nameof(Roles));
        }

        var role = await _roleManager.FindByIdAsync(id);
        if (role != null)
        {
            await _roleManager.DeleteAsync(role);
        }

        return RedirectToAction(nameof(Roles));
    }

    [HttpGet("Users")]
    public async Task<IActionResult> Users(string? sort = null, string? order = null)
    {
        var roles = await _roleManager.Roles
            .Select(r => r.Name ?? string.Empty)
            .Where(r => r != string.Empty)
            .OrderBy(r => r)
            .ToListAsync();

        var usersQuery = _userManager.Users.AsQueryable();
        var desc = string.Equals(order, "desc", StringComparison.OrdinalIgnoreCase);
        usersQuery = (sort ?? "email").ToLowerInvariant() switch
        {
            "id" => desc ? usersQuery.OrderByDescending(u => u.Id) : usersQuery.OrderBy(u => u.Id),
            _ => desc ? usersQuery.OrderByDescending(u => u.Email) : usersQuery.OrderBy(u => u.Email)
        };

        var users = await usersQuery.ToListAsync();

        var userModels = new List<AdminUserItemViewModel>();
        foreach (var user in users)
        {
            var userRoles = await _userManager.GetRolesAsync(user);
            userModels.Add(new AdminUserItemViewModel
            {
                UserId = user.Id,
                Email = user.Email ?? user.UserName ?? "(no email)",
                Roles = userRoles.OrderBy(r => r).ToList()
            });
        }

        var model = new AdminUsersViewModel
        {
            Users = userModels,
            AllRoles = roles
        };

        ViewData["Sort"] = sort ?? "email";
        ViewData["Order"] = order ?? "asc";
        return View(model);
    }

    [HttpPost("Users/AddRole")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddUserRole(string userId, string roleName)
    {
        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(roleName))
        {
            return RedirectToAction(nameof(Users));
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return RedirectToAction(nameof(Users));
        }

        if (await _roleManager.RoleExistsAsync(roleName))
        {
            await _userManager.AddToRoleAsync(user, roleName);
        }

        return RedirectToAction(nameof(Users));
    }

    [HttpPost("Users/RemoveRole")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveUserRole(string userId, string roleName)
    {
        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(roleName))
        {
            return RedirectToAction(nameof(Users));
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return RedirectToAction(nameof(Users));
        }

        await _userManager.RemoveFromRoleAsync(user, roleName);
        return RedirectToAction(nameof(Users));
    }
}
