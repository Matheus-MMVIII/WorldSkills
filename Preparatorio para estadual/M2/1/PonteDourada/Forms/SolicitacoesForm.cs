using System.Drawing;
using System.Globalization;
using System.IO;
using PonteDourada.Models;
using PonteDourada.Repositories;

namespace PonteDourada.Forms;

public partial class SolicitacoesForm : Form
{
    private int _clienteId;

    private readonly List<Image> _imagens = new();

    public SolicitacoesForm()
    {
        InitializeComponent();

        ConfigurarTabela();

        Load += SolicitacoesForm_Load;

        btnBuscar.Click += BtnBuscar_Click;
        btnLimpar.Click += BtnLimpar_Click;

        dgvSolicitacoes.CellToolTipTextNeeded +=
            DgvSolicitacoes_CellToolTipTextNeeded;

        FormClosed += (_, _) => LimparImagens();
    }

    public SolicitacoesForm(Usuario usuario) : this()
    {
        _clienteId = usuario.Id;

        lblUsuario.Text = $"Cliente: {usuario.Login}";
    }

    private void ConfigurarTabela()
    {
        dgvSolicitacoes.AutoGenerateColumns = false;

        dgvSolicitacoes.ReadOnly = true;

        dgvSolicitacoes.AllowUserToAddRows = false;

        dgvSolicitacoes.AllowUserToDeleteRows = false;

        dgvSolicitacoes.MultiSelect = false;

        dgvSolicitacoes.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;

        dgvSolicitacoes.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        dgvSolicitacoes.RowTemplate.Height = 75;

        dgvSolicitacoes.Columns.Clear();

        dgvSolicitacoes.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Id",
            Visible = false
        });

        dgvSolicitacoes.Columns.Add(new DataGridViewImageColumn
        {
            Name = "FotoTipo",
            HeaderText = "Imagem",
            ImageLayout = DataGridViewImageCellLayout.Zoom,
            FillWeight = 15
        });

        dgvSolicitacoes.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "TipoProduto",
            HeaderText = "Tipo de produto",
            FillWeight = 20
        });

        dgvSolicitacoes.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "DescricaoResumida",
            HeaderText = "Descrição",
            FillWeight = 35
        });

        dgvSolicitacoes.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Validade",
            HeaderText = "Validade",
            FillWeight = 15
        });

        dgvSolicitacoes.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Status",
            HeaderText = "Status",
            FillWeight = 15
        });

        dgvSolicitacoes.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ValorTotal",
            HeaderText = "Valor total",
            FillWeight = 20
        });
    }

    private void SolicitacoesForm_Load(object? sender, EventArgs e)
    {
        CarregarSolicitacoes();
    }

    private void CarregarSolicitacoes()
    {
        try
        {
            dgvSolicitacoes.Rows.Clear();

            LimparImagens();

            SolicitacaoRepository repository = new();

            List<SolicitacaoResumo> solicitacoes =
                repository.ListarPorCliente(
                    _clienteId,
                    txtFiltroProduto.Text
                );

            foreach (SolicitacaoResumo solicitacao in solicitacoes)
            {
                Image? imagem = null;

                if (solicitacao.FotoTipo != null)
                {
                    imagem = CriarImagem(solicitacao.FotoTipo);

                    _imagens.Add(imagem);
                }

                string descricao = solicitacao.Descricao.Length > 45
                    ? solicitacao.Descricao[..45] + "..."
                    : solicitacao.Descricao;

                int indice = dgvSolicitacoes.Rows.Add(
                    solicitacao.Id,
                    imagem,
                    solicitacao.TipoProdutoPredominante ?? "Sem produtos",
                    descricao,
                    solicitacao.Validade.ToString("dd/MM/yyyy"),
                    solicitacao.Status,
                    solicitacao.ValorTotal.ToString(
                        "C2",
                        new CultureInfo("pt-BR")
                    )
                );

                DataGridViewRow linha = dgvSolicitacoes.Rows[indice];

                linha.Tag = solicitacao;

                Color cor = solicitacao.Status switch
                {
                    "Vencida" => Color.Red,
                    "Vencendo" => Color.DarkOrange,
                    _ => Color.Green
                };

                linha.Cells["Status"].Style.ForeColor = cor;
                linha.Cells["Status"].Style.Font = new Font(dgvSolicitacoes.Font, FontStyle.Bold);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Erro ao carregar solicitações: {ex.Message}",
                "Erro",
                MessageBoxButtons.OK, MessageBoxIcon.Error
            );
        }
    }

    private Image CriarImagem(byte[] bytes)
    {
        using MemoryStream stream = new(bytes);

        using Image imagem = Image.FromStream(stream);

        return new Bitmap(imagem);
    }

    private void LimparImagens()
    {
        foreach (Image imagem in _imagens)
            imagem.Dispose();

        _imagens.Clear();
    }

    private void BtnBuscar_Click(object? sender, EventArgs e)
    {
        CarregarSolicitacoes();
    }

    private void BtnLimpar_Click(object? sender, EventArgs e)
    {
        txtFiltroProduto.Clear();

        CarregarSolicitacoes();
    }

    private void DgvSolicitacoes_CellToolTipTextNeeded(object? sender, DataGridViewCellToolTipTextNeededEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        if (dgvSolicitacoes.Columns[e.ColumnIndex].Name != "DescricaoResumida")
            return;

        if (dgvSolicitacoes.Rows[e.RowIndex].Tag is SolicitacaoResumo solicitacao)
        {
            e.ToolTipText = solicitacao.Descricao;
        }
    }

    private void lblUsuario_Click(object sender, EventArgs e)
    {

    }

    private void label1_Click(object sender, EventArgs e)
    {

    }
}