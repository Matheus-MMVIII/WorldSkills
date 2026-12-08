
using Microsoft.Data.SqlClient;
using Sessao3Mobile.API.Data;
using Sessao3Mobile.API.DTOs.Auth;
using Sessao3Mobile.API.Models;

namespace Sessao3Mobile.API.Services;

public class AuthService
{
    private readonly SqlConnectionFactory _connectionFactory;

    public AuthService(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<Usuario?> AutenticarAsync(LoginRequest request)
    {
        await using var connection =
            _connectionFactory.CreateConnection();

        await connection.OpenAsync();

        const string sql = """
            SELECT
                u.Id,
                u.Login,
                u.SenhaHash,
                u.Perfil,
                p.Nome
            FROM Usuario u
            INNER JOIN Pessoa p ON p.Id = u.Id
            WHERE u.Login = @Cpf
            """;

        using var command = new SqlCommand(sql, connection);

        command.Parameters.AddWithValue("@Cpf", request.Cpf);

        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        var usuario = new Usuario
        {
            Id = reader.GetInt32(0),
            Login = reader.GetString(1),
            SenhaHash = reader.GetString(2),
            Perfil = reader.GetString(3),
            Nome = reader.GetString(4)
        };

        // Compatibilidade com as senhas de teste do SQL fornecido.
        // Na autenticação definitiva, usar verificação de hash.
        if (usuario.SenhaHash != request.Senha)
            return null;

        return usuario;
    }
}
