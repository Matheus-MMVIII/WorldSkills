
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Sessao3Mobile.API.Data;

namespace Sessao3Mobile.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DiagnosticoController : ControllerBase
{
    private readonly SqlConnectionFactory _connectionFactory;

    public DiagnosticoController(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    [HttpGet("banco")]
    public async Task<IActionResult> TestarBanco()
    {
        try
        {
            using var connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            using var command = new SqlCommand(
                "SELECT DB_NAME()",
                connection
            );

            var banco = await command.ExecuteScalarAsync();

            using var countCommand = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.Usuario",
                connection
            );

            var totalUsuarios = Convert.ToInt32(
                await countCommand.ExecuteScalarAsync()
            );

            return Ok(new
            {
                conectado = true,
                banco,
                totalUsuarios
            });
        }
        catch (SqlException ex)
        {
            return StatusCode(500, new
            {
                conectado = false,
                erro = ex.Message
            });
        }
    }
}
