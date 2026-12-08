
namespace Sessao3Mobile.API.DTOs.Auth;

public class LoginResponse
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string Cpf { get; set; } = string.Empty;

    public string Perfil { get; set; } = string.Empty;
}
