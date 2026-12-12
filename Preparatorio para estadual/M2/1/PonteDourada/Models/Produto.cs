namespace PonteDourada.Models;

public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public double Valor { get; set; }
    public int TipoId { get; set; }
    public int FornecedorId { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public DateTime Validade { get; set; }
    public DateTime DataHoraCadastro { get; set; }
    public int Estoque { get; set; }
    public byte[]? Foto { get; set; }
}