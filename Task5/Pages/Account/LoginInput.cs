using System.ComponentModel.DataAnnotations;

namespace Task5.Pages.Account;

public class LoginInput
{
    [Required(ErrorMessage = "Enter email")]
    [EmailAddress(ErrorMessage = "Enter valid email")]
    public string Email { get; set; } = string.Empty;
    [Required(ErrorMessage = "Enter password")]
    public string Password { get; set; } = string.Empty;
}