using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MimeKit.Utils;
using Task5.Data;

namespace Task5.Pages.Account;

public class RegistrationModel : PageModel
{
    private readonly AppDbContext context;
    private readonly PasswordHasher<User> passwordHasher;
    private readonly ILogger<RegistrationModel> logger;

    public RegistrationModel(AppDbContext context, PasswordHasher<User> passwordHasher, ILogger<RegistrationModel> logger)
    {
        this.context = context;
        this.passwordHasher = passwordHasher;
        this.logger = logger;
    }
    
    [BindProperty]
    public RegistrationInput Input { get; set; } = new RegistrationInput();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }
        string normalEmail = Input.Email.Trim().ToLowerInvariant();
        string confirmationToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        User user = new User();
        user.Email = normalEmail;
        user.Name = Input.Name.Trim();
        user.Status = "unverified";
        user.CreatedAt = DateTime.UtcNow;
        user.ConfirmToken = confirmationToken;
        user.PasswordHash = passwordHasher.HashPassword(user, Input.Password);
        try
        {
            context.Users.Add(user);
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            ModelState.AddModelError("Error with adding the new user", ex.Message);
            return Page();
        }
        string confirmationLink =
            $"{Request.Scheme}://{Request.Host}/Account/Confirmation?token={Uri.EscapeDataString(confirmationToken)}";
        logger.LogInformation($"Confirmation link: {confirmationLink}");
        TempData["Success"] = "Account successfully registered, check your email to confirm";
        return RedirectToPage("/Account/Login");
    }

    public void OnGet()
    {
    }
}