using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Task5.Data;
using System.Linq;

namespace Task5.Pages.Account;

public class LoginModel : PageModel
{
    private readonly AppDbContext context;
    private readonly PasswordHasher<User> passwordHasher;

    public LoginModel(AppDbContext context, PasswordHasher<User> passwordHasher)
    {
        this.context = context;
        this.passwordHasher = passwordHasher;
    }
    
    public LoginInput LoginInput { get; set; } = new LoginInput();
    
    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }
        string normalEmail = LoginInput.Email.Trim().ToLowerInvariant();
        User? user = await context.Users.FirstOrDefaultAsync(x => x.Email.ToLower() == normalEmail);
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Incorrect email or password");
            return Page();
        }
        PasswordVerificationResult passwordVerificationResult =
            passwordHasher.VerifyHashedPassword(user, user.PasswordHash, LoginInput.Password);
        if (passwordVerificationResult == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(string.Empty, "Incorrect email or password");
            return Page();
        }
        if (user.Status == "Blocked")
        {
            ModelState.AddModelError(string.Empty, "Account is blocked");
            return Page();
        }
        user.LastLoginAt = DateTime.UtcNow;
        await context.SaveChangesAsync();
        return RedirectToPage("/Users/Index");
    }
}