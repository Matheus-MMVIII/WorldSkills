
using Microsoft.AspNetCore.Mvc;
using Sessao3Mobile.API.DTOs.Auth;
using Sessao3Mobile.API.Services;

namespace Sessao3Mobile.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var usuario = await _authService.AutenticarAsync(request);

        if (usuario == null)
        {
            return Unauthorized(new
            {
                mensagem = "CPF ou senha inválidos."
            });
        }

        var response = new LoginResponse
        {
            Id = usuario.Id,
            Nome = usuario.Nome,
            Cpf = usuario.Login,
            Perfil = usuario.Perfil
        };

        return Ok(response);
    }
}
