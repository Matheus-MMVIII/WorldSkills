using Microsoft.Data.SqlClient;
using PonteDourada.Data;
using PonteDourada.Models;

namespace PonteDourada.Repositories;

public class UsuarioRepository
{
    public Usuario? BuscarPorLogin(string login)
    {
        const string sql = @"
            SELECT
                u.Id,
                u.Login,
                u.SenhaHash,
                CASE
                    WHEN c.Id IS NOT NULL THEN 'Cliente'
                    WHEN f.Id IS NOT NULL THEN 'Fornecedor'
                    ELSE 'Indefinido'
                END AS Perfil
            FROM Usuario u
            LEFT JOIN Cliente c ON c.Id = u.Id
            LEFT JOIN Fornecedor f ON f.Id = u.Id
            WHERE u.Login = @Login;
        ";

        using SqlConnection conexao =
            ConexaoBD.CriarConexao();

        using SqlCommand comando = new(sql, conexao);

        comando.Parameters.AddWithValue("@Login", login);

        conexao.Open();

        using SqlDataReader reader = comando.ExecuteReader();

        if (!reader.Read())
            return null;

        return new Usuario
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            Login = reader.GetString(reader.GetOrdinal("Login")),
            SenhaHash = reader.GetString(reader.GetOrdinal("SenhaHash")),
            Perfil = reader.GetString(reader.GetOrdinal("Perfil"))
        };
    }
}