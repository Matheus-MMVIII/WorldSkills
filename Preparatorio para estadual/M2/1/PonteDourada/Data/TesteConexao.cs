using System;
using Microsoft.Data.SqlClient;

namespace PonteDourada.Data;

public class TesteConexao
{
    public static void Executar()
    {
        try
        {
            using SqlConnection conexao =
                ConexaoBD.CriarConexao();

            conexao.Open();

            Console.WriteLine("Conexão estabelecida!");

            using SqlCommand comando = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.Produto",
                conexao
            );

            int quantidade = (int)comando.ExecuteScalar();

            Console.WriteLine($"Produtos cadastrados: {quantidade}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro: {ex.Message}");
        }
    }
}