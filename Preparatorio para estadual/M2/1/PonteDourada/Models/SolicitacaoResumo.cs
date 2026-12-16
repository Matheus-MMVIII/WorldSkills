namespace PonteDourada.Models;

public class SolicitacaoResumo
{
    public int Id { get; set; }

    public string Descricao { get; set; } = string.Empty;

    public DateTime Validade { get; set; }

    public DateTime DataHoraCadastro { get; set; }

    public double ValorTotal { get; set; }

    public int QuantidadeProdutos { get; set; }

    public string? TipoProdutoPredominante { get; set; }

    public byte[]? FotoTipo { get; set; }

    public string Status
    {
        get
        {
            int dias = (Validade.Date - DateTime.Today).Days;

            if (dias < 0)
                return "Vencida";

            if (dias <= 7)
                return "Vencendo";

            return "Válida";
        }
    }
}