using System.ComponentModel.DataAnnotations;

namespace Task5.Pages.Account;

public class RegistrationInput
{
    [Required(ErrorMessage = "Enter name")]
    public string Name { get; set; } = string.Empty;
    [Required(ErrorMessage = "Enter email")]
    public string Email { get; set; } = string.Empty;
    [Required(ErrorMessage = "Enter password")]
    public string Password { get; set; } = string.Empty;
}