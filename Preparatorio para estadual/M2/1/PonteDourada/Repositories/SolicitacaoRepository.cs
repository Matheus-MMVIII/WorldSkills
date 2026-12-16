using Microsoft.Data.SqlClient;
using System.Data;
using PonteDourada.Data;
using PonteDourada.Models;

namespace PonteDourada.Repositories;

public class SolicitacaoRepository
{
    public List<SolicitacaoResumo> ListarPorCliente(int clienteId, string? filtroProduto = null)
    {
        const string sql = @"
            SELECT
                s.Id,
                s.Descricao,
                s.Validade,
                s.DataHoraCadastro,
                ISNULL(itens.ValorTotal, 0) AS ValorTotal,
                ISNULL(itens.QuantidadeProdutos, 0) AS QuantidadeProdutos,
                tipo.Nome AS TipoPredominante,
                foto.Foto AS FotoTipo

            FROM dbo.Solicitacao s

            OUTER APPLY
            (
                SELECT
                    SUM(p.Valor) AS ValorTotal,
                    COUNT(ps.Id) AS QuantidadeProdutos
                FROM dbo.ProdutoSolicitacao ps
                INNER JOIN dbo.Produto p
                    ON p.Id = ps.ProdutoId
                WHERE ps.SolicitcaoId = s.Id
            ) itens

            OUTER APPLY
            (
                SELECT TOP 1
                    tp.Id,
                    tp.Nome
                FROM dbo.ProdutoSolicitacao psTipo
                INNER JOIN dbo.Produto pTipo
                    ON pTipo.Id = psTipo.ProdutoId
                INNER JOIN dbo.TiposProduto tp
                    ON tp.Id = pTipo.TipoId
                WHERE psTipo.SolicitcaoId = s.Id
                GROUP BY tp.Id, tp.Nome
                ORDER BY COUNT(*) DESC, tp.Nome
            ) tipo

            OUTER APPLY
            (
                SELECT TOP 1
                    pFoto.Foto
                FROM dbo.ProdutoSolicitacao psFoto
                INNER JOIN dbo.Produto pFoto
                    ON pFoto.Id = psFoto.ProdutoId
                WHERE psFoto.SolicitcaoId = s.Id
                  AND pFoto.TipoId = tipo.Id
                  AND pFoto.Foto IS NOT NULL
                ORDER BY pFoto.Id
            ) foto

            WHERE s.ClienteId = @ClienteId

            AND
            (
                @FiltroProduto IS NULL
                OR EXISTS
                (
                    SELECT 1
                    FROM dbo.ProdutoSolicitacao psFiltro
                    INNER JOIN dbo.Produto pFiltro
                        ON pFiltro.Id = psFiltro.ProdutoId
                    WHERE psFiltro.SolicitcaoId = s.Id
                      AND pFiltro.Nome LIKE '%' + @FiltroProduto + '%'
                )
            )

            ORDER BY s.DataHoraCadastro DESC;
        ";

        List<SolicitacaoResumo> solicitacoes = new();

        using SqlConnection conexao = ConexaoBDWindows.CriarConexao();

        using SqlCommand comando = new(sql, conexao);

        comando.Parameters.Add("@ClienteId", SqlDbType.Int).Value = clienteId;

        comando.Parameters.Add("@FiltroProduto", SqlDbType.VarChar, 100)
            .Value = string.IsNullOrWhiteSpace(filtroProduto)
                ? DBNull.Value
                : filtroProduto.Trim();

        conexao.Open();

        using SqlDataReader reader = comando.ExecuteReader();

        while (reader.Read())
        {
            solicitacoes.Add(new SolicitacaoResumo
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),

                Descricao = reader.GetString(reader.GetOrdinal("Descricao")),

                Validade = reader.GetDateTime(reader.GetOrdinal("Validade")),

                DataHoraCadastro = reader.GetDateTime(reader.GetOrdinal("DataHoraCadastro")),

                ValorTotal = Convert.ToDouble(reader["ValorTotal"]),

                QuantidadeProdutos = Convert.ToInt32(reader["QuantidadeProdutos"]),

                TipoProdutoPredominante = reader["TipoPredominante"] == DBNull.Value
                    ? null
                    : reader["TipoPredominante"].ToString(),

                FotoTipo = reader["FotoTipo"] == DBNull.Value
                    ? null
                    : (byte[])reader["FotoTipo"]
            });
        }

        return solicitacoes;
    }
}