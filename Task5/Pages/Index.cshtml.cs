using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Task5.Data;

namespace Task5.Pages;

public class IndexModel : PageModel
{
    private readonly AppDbContext databaseContext;

    public IndexModel(AppDbContext databaseContext)
    {
        this.databaseContext = databaseContext;
    }

    public int UsersCount { get; private set; }

    public async Task OnGetAsync()
    {
        UsersCount = await databaseContext.Users.CountAsync();
    }
}