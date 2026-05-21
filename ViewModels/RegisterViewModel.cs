using System.ComponentModel.DataAnnotations;

namespace GamesShow.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Email é obrigatório")]
    [EmailAddress(ErrorMessage = "Email inválido")]
    public required string Email { get; set; }

    [Required(ErrorMessage = "Senha é obrigatória")]
    [DataType(DataType.Password)]
    [MinLength(6, ErrorMessage = "Senha deve ter pelo menos 6 caracteres")]
    public required string Password { get; set; }

    [Required(ErrorMessage = "Confirmação de senha obrigatória")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "As senhas não coincidem")]
    public required string ConfirmPassword { get; set; }
}