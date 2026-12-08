using System.ComponentModel.DataAnnotations;

namespace Sessao3Mobile.API.DTOs.Auth;

public class LoginRequest
{
    [Required(ErrorMessage = "CPF obrigatório.")]
    [RegularExpression(@"^\d{11}$",
        ErrorMessage = "CPF deve conter 11 dígitos.")]
    public string Cpf { get; set; } = string.Empty;

    [Required(ErrorMessage = "Senha obrigatória.")]
    public string Senha { get; set; } = string.Empty;
}