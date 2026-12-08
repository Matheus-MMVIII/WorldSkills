using System.ComponentModel.DataAnnotations;

namespace Sessao3Mobile.API.DTOs.Usuarios;

public class CriarUsuarioRequest
{
    [Required(ErrorMessage = "Nome obrigatório.")]
    [StringLength(100, ErrorMessage = "Nome deve ter no máximo 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "CPF obrigatório.")]
    [RegularExpression(@"^\d{11}$",
        ErrorMessage = "CPF deve conter 11 dígitos.")]
    public string Cpf { get; set; } = string.Empty;

    [Required(ErrorMessage = "Data de nascimento e obrigatório.")]
    public DateOnly? DataNascimento { get; set; }

    [Required(ErrorMessage = "Telefone obrigatório.")]
    [StringLength(20, ErrorMessage = "Telefone inválido.")]
    public string Telefone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Senha obrigatória.")]
    public string Senha { get; set; } = string.Empty;

    [Required(ErrorMessage = "Senha de confirmação obrigatória.")]
    [Compare(nameof(Senha), ErrorMessage = "As senhas não correspondem.")]
    public string ConfirmarSenha { get; set; } = string.Empty;

    [Required(ErrorMessage = "Perfil obrigatório.")]
    [RegularExpression(@"^(Idoso|Cuidador|Familiar)$", ErrorMessage = "Perfil deve ser Idoso, Cuidador ou Familiar.")]
    public string Perfil { get; set; } = string.Empty;

}