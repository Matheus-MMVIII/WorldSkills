using System.Runtime.Versioning;
using Sessao3Mobile.API.Services;
using Sessao3Mobile.API.DTOs.Usuarios;
using Microsoft.AspNetCore.Mvc;

namespace Sessao3Mobile.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuariosController : ControllerBase
{
    private readonly UsuarioService _usuarioService;

    public UsuariosController(UsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarUsuarioRequest request)
    {
        var erro = await _usuarioService.ValidarCadastroAsync(request);

        if (erro != null)
        {
            return BadRequest(new { message = erro });
        }

        return Ok(new { message = "Validações realizadas com sucesso."});
    }
}