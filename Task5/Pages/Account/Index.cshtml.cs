using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure.Internal;
using Task5.Data;

namespace Task5.Pages.Account;

[Authorize]
public class IndexModel : PageModel
{
    private readonly AppDbContext context;

    public IndexModel(AppDbContext context)
    {
        this.context = context;
    }

    public IList<User> Users { get; private set; } = new List<User>();

    public async Task OnGetAsync()
    {
        Users = await context.Users
            .AsNoTracking()
            .OrderBy(user => user.LastLoginAt == null)
            .ThenByDescending(user => user.LastLoginAt)
            .ThenBy(user => user.Id)
            .ToListAsync();
    }

    public async Task<IActionResult?> OnPostAsync(string action, List<long>? selectedIds)
    {
        if (selectedIds == null || selectedIds.Count == 0)
        {
            TempData["StatusMessage"] = "No users selected.";
            return RedirectToPage();
        }
        int affected = 0;
        switch (action)
        {
            case "block":
                affected = await context.Users
                    .Where(user => selectedIds.Contains(user.Id))
                    .ExecuteUpdateAsync(setters => setters.SetProperty(user => user.Status, "blocked"));
                break;
            case "unblock":
                affected = await context.Users
                    .Where(user => selectedIds.Contains(user.Id) && user.Status == "blocked")
                    .ExecuteUpdateAsync(setters => setters.SetProperty(user => user.Status, "active"));
                break;
            case "delete":
                affected = await context.Users.Where(user => selectedIds.Contains(user.Id)).ExecuteDeleteAsync();
                break;
            case "delete_unverified":
                affected = await context.Users.Where(user => selectedIds.Contains(user.Id) && user.Status == "unverified").ExecuteDeleteAsync();
                break;
        }
        TempData["StatusMessage"] = $"Action '{action}' applied to {affected} user(s).";
        return RedirectToPage();
    }
}