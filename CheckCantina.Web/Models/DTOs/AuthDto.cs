using System.ComponentModel.DataAnnotations;

namespace CheckCantina.Web.Models.DTOs;

public class LoginDto
{
    [Display(Name = "Email instituțional UPB")]
    [Required(ErrorMessage = "Adresa de email este obligatorie.")]
    [EmailAddress(ErrorMessage = "Introdu o adresă de email validă.")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Parolă")]
    [Required(ErrorMessage = "Parola este obligatorie.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}

public class RegisterDto
{
    [Display(Name = "Nume complet")]
    [Required(ErrorMessage = "Numele complet este obligatoriu.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Numele trebuie să aibă între 3 și 100 de caractere.")]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Email instituțional UPB")]
    [Required(ErrorMessage = "Adresa de email este obligatorie.")]
    [EmailAddress(ErrorMessage = "Introdu o adresă de email validă.")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Parolă")]
    [Required(ErrorMessage = "Parola este obligatorie.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Parola trebuie să aibă cel puțin 6 caractere.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Confirmă parola")]
    [Required(ErrorMessage = "Confirmarea parolei este obligatorie.")]
    [Compare(nameof(Password), ErrorMessage = "Parolele nu coincid.")]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class AuthenticatedUserDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}
