using Microsoft.Data.SqlClient;
using System.Data;
using Sessao3Mobile.API.Data;
using Sessao3Mobile.API.DTOs.Usuarios;

namespace Sessao3Mobile.API.Services;

public class UsuarioService
{
    private readonly SqlConnectionFactory _connectionFactory;

    public UsuarioService(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<string?> ValidarCadastroAsync(CriarUsuarioRequest request)
    {
        var hoje = DateOnly.FromDateTime(DateTime.Today);
        var nascimento = request.DataNascimento!.Value;

        if (nascimento > hoje)
        {
            return "Data de nascimento inválida.";
        }

        if (request.Perfil == "Idoso" && nascimento > hoje.AddYears(65))
        {
            return "O idoso deve possuir pelo menos 65 anos.";
        }
        await using var connection =
            _connectionFactory.CreateConnection();

        await connection.OpenAsync();

        const string sql = """
            SELECT CASE
                WHEN EXISTS (
                    SELECT 1 FROM Cliente WHERE CPF = @Cpf
                )
                OR EXISTS (
                    SELECT 1 FROM Usuario WHERE Login = @Cpf
                )
                THEN 1
                ELSE 0
            END
            """;

        using var command = new SqlCommand(sql, connection);

        command.Parameters.Add("@Cpf", SqlDbType.VarChar, 255)
            .Value = request.Cpf;

        var existe = Convert.ToInt32(
            await command.ExecuteScalarAsync()
        );

        if (existe > 0)
            return "Este CPF já está cadastrado.";

        return null;
    }
}