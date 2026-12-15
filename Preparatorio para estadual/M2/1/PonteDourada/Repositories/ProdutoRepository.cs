using System.Data;
using Microsoft.Data.SqlClient;
using PonteDourada.Data;
using PonteDourada.Models;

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

    public List<TipoProduto> ListarTipos()
    {
        const string sql = @"
            SELECT Id, Nome
            FROM TiposProduto
            ORDER BY Nome;
        ";

        List<TipoProduto> tipos = new();

        using SqlConnection conexao = ConexaoBD.CriarConexao();
        using SqlCommand comando = new(sql, conexao);

        conexao.Open();

        using SqlDataReader reader = comando.ExecuteReader();

        while (reader.Read())
        {
            tipos.Add(new TipoProduto
            {
                Id = reader.GetInt32(0),
                Nome = reader.GetString(1)
            });
        }

        return tipos;
    }

    public Produto? BuscarPorId(int id, int fornecedorId)
    {
        const string sql = @"
            SELECT *
            FROM Produto
            WHERE Id = @Id
                AND FornecedorId = @FornecedorId;
        ";
        
        using SqlConnection conexao = ConexaoBD.CriarConexao();
        using SqlCommand comando = new(sql, conexao);

        comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        comando.Parameters.Add("@FornecedorId", SqlDbType.Int).Value = fornecedorId;

        conexao.Open();

        using SqlDataReader reader = comando.ExecuteReader();

        if (!reader.Read())
            return null;

        return new Produto
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            Nome = reader.GetString(reader.GetOrdinal("Nome")),
            Valor = reader.IsDBNull(reader.GetOrdinal("Valor"))
                ? 0 : reader.GetDouble(reader.GetOrdinal("Valor")),
            TipoId = reader.GetInt32(reader.GetOrdinal("TipoId")),
            FornecedorId = reader.GetInt32(reader.GetOrdinal("FornecedorId")),
            Descricao = reader.IsDBNull(reader.GetOrdinal("Descricao"))
                ? "" : reader.GetString(reader.GetOrdinal("Descricao")),
            Validade = reader.GetDateTime(reader.GetOrdinal("Validade")),
            DataHoraCadastro = reader.GetDateTime(reader.GetOrdinal("DataHoraCadastro")),
            Estoque = reader.IsDBNull(reader.GetOrdinal("Estoque"))
                ? 0 : reader.GetInt32(reader.GetOrdinal("Estoque")),
            Foto = reader.IsDBNull(reader.GetOrdinal("Foto"))
                ? null : (byte[])reader["Foto"]
        };
    }

    public bool ExisteNome(string nome, int fornecedorId, int? produtoId = null)
    {
        const string sql = @"
            SELECT COUNT(1)
            FROM Produto
            WHERE Nome = @Nome
            AND FornecedorId = @FornecedorId
            AND (@ProdutoId IS NULL OR Id<> @ProdutoId)
            ";
        
        using SqlConnection conexao = ConexaoBD.CriarConexao();
        using SqlCommand comando = new(sql, conexao);

        comando.Parameters.Add("@Nome", SqlDbType.VarChar, 100).Value = nome;
        comando.Parameters.Add("@FornecedorId", SqlDbType.Int).Value = fornecedorId;
        comando.Parameters.Add("@ProdutoId", SqlDbType.Int).Value = produtoId.HasValue ? produtoId.Value : DBNull.Value;

        conexao.Open();

        return Convert.ToInt32(comando.ExecuteScalar()) > 0;
    }

    public void Inserir(Produto produto)
    {
        const string sql = @"
            INSERT INTO Produto
            (Nome, Valor, TipoId, FornecedorId, Descricao, Validade, DataHoraCadastro, Estoque, Foto)
            VALUES
            (@Nome, @Valor, @TipoId, @FornecedorId, @Descricao, @Validade, @DataHoraCadastro, @Estoque, @Foto)
        ";

        using SqlConnection conexao = ConexaoBD.CriarConexao();
        using SqlCommand comando = new(sql, conexao);

        AdicionarParametros(comando, produto);

        comando.Parameters.Add("@DataHoraCadastro", SqlDbType.DateTime).Value = DateTime.Now;

        conexao.Open();
        comando.ExecuteNonQuery();
    }
    
    public void Atuaizar(Produto produto)
    {
        const string sql = @"
            UPDATE Produtos
            SET Nome = @Nome,
                Valor = @Valor,
                TipoId = @TipoId,
                FornecedorId = @FornecedorId,
                Descricao = @Descricao,
                Validade = @Validade,
                Estoque = @Estoque,
                Foto = @Foto
            WHERE Id = @Id
                AND FornecedorId = @FornecedorId;
        ";

        using SqlConnection conexao = ConexaoBD.CriarConexao();
        using SqlCommand comando = new(sql, conexao);

        AdicionarParametros(comando, produto);

        comando.Parameters.Add("@Id", SqlDbType.Int).Value = produto.Id;

        conexao.Open();

        int linhas = comando.ExecuteNonQuery();

        if (linhas == 0)
        {
            throw new Exception("Produto não encontrado para atualização.");
        }
    }

    private static void AdicionarParametros(SqlCommand comando, Produto produto)
    {
        comando.Parameters.Add("@Nome", SqlDbType.VarChar).Value = produto.Nome;
        comando.Parameters.Add("@Valor", SqlDbType.Float).Value = produto.Valor;
        comando.Parameters.Add("@TipoId", SqlDbType.Int).Value = produto.TipoId;
        comando.Parameters.Add("@FornecedorId", SqlDbType.Int).Value = produto.FornecedorId;
        comando.Parameters.Add("@Descricao", SqlDbType.VarChar, 50).Value = produto.Descricao;
        comando.Parameters.Add("@Validade", SqlDbType.Date).Value = produto.Validade;
        comando.Parameters.Add("@Estoque", SqlDbType.Int).Value = produto.Estoque;
        comando.Parameters.Add("@Foto", SqlDbType.VarBinary, -1).Value = produto.Foto != null ? produto.Foto : DBNull.Value;
    }
}