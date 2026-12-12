using System.Data;
using Microsoft.Data.SqlClient;
using PonteDourada.Data;

namespace PonteDourada.Repositories;

public class ProdutoRepository
{
    public DataTable ListarPorFornecedor(int fornecedorId)
    {
        const string sql = @"
            SELECT
                p.Id,
                p.Nome,
                tp.Nome AS TipoProduto,
                p.Validade,
                p.DataHoraCadastro
            FROM Produto p
            INNER JOIN TiposProduto tp
                ON tp.Id = p.TipoId
            WHERE p.FornecedorId = @FornecedorId
            ORDER BY p.Nome;
        ";

        using SqlConnection conexao = ConexaoBD.CriarConexao();

        using SqlCommand comando = new(sql, conexao);

        comando.Parameters.Add("@FornecedorId", SqlDbType.Int).Value = fornecedorId;

        using SqlDataAdapter adapter = new(comando);

        DataTable tabela = new();

        adapter.Fill(tabela);

        return tabela;
    }
}