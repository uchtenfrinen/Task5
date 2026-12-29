using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Task5.Data;

namespace Task5.Pages.Account;

public class ConfirmationModel : PageModel
{
    private readonly AppDbContext context;
    
    public ConfirmationModel(AppDbContext context)
    {
        this.context = context;
    }
    
    public string? Message { get; private set; }
    public bool IsSuccess { get; private set; }

    public async Task OnGetAsync(string token)
    {
        if (string.IsNullOrEmpty(token))
        {
            Message = "Link has expired";
            IsSuccess = false;
            return;
        }
        User? user = await context.Users.FirstOrDefaultAsync(item =>  item.ConfirmToken == token);
        if (user == null)
        {
            Message = "User not found";
            IsSuccess = false;
            return;
        }
        if (user.Status == "blocked")
        {
            Message = "User is blocked";
            IsSuccess = false;
            return;
        }
        if (user.Status == "unverified")
        {
            user.Status = "verified";
            user.ConfirmToken = null;
            await context.SaveChangesAsync();
            Message = "User has been verified";
            IsSuccess = true;
            return;
        }
        Message = "User is already confirmed";
        IsSuccess = true;
    }
}