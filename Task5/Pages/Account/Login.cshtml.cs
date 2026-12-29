using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Task5.Data;
using System.Linq;
using System.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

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
    [BindProperty]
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
        if (user.Status == "blocked")
        {
            ModelState.AddModelError(string.Empty, "Account is blocked");
            return Page();
        }
        user.LastLoginAt = DateTime.UtcNow;
        await context.SaveChangesAsync();
        List<Claim> claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Email, user.Email)
        };
        ClaimsIdentity identity = new ClaimsIdentity(claims, "ApplicationCookie");
        ClaimsPrincipal principal = new ClaimsPrincipal(identity);
        AuthenticationProperties authenticationProperties = new AuthenticationProperties();
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authenticationProperties);
        return RedirectToPage("/Account/Index");
    }
}