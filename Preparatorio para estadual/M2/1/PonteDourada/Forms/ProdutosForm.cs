using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using PonteDourada.Models;
using PonteDourada.Repositories;

namespace PonteDourada.Forms
{
    public partial class ProdutosForm : Form
    {

        private int _fornecedorId;

        public ProdutosForm()
        {
            InitializeComponent();

            ConfigurarTabela();

            Load += ProdutosForm_Load;

            dgvProdutos.CellFormatting += DvgProdutos_CellFormatting;

            btnEditar.Click += BtnEditar_Click;
            btnNovo.Click += BtnNovo_Click;
        }

        public ProdutosForm(Usuario usuario) : this()
        {
            _fornecedorId = usuario.Id;

            lblUsuario.Text = $"Fornecedor: {usuario.Login}";
        }

        private void ProdutosForm_Load(object? sender, EventArgs e)
        {
            CarregarProdutos();
        }

        private void ConfigurarTabela()
        {
            dgvProdutos.ReadOnly = true;
            dgvProdutos.AllowUserToAddRows = false;
            dgvProdutos.AllowUserToDeleteRows = false;

            dgvProdutos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvProdutos.MultiSelect = false;

            dgvProdutos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void CarregarProdutos()
        {
            try
            {
                ProdutoRepository repository = new();

                var produtos = repository.ListarPorFornecedor(_fornecedorId);

                dgvProdutos.DataSource = produtos;

                dgvProdutos.Columns["Id"]!.Visible = false;

                dgvProdutos.Columns["Nome"]!.HeaderText = "Nome do produto";

                dgvProdutos.Columns["TipoProduto"]!.HeaderText = "Tipo do produto";

                dgvProdutos.Columns["Validade"]!.HeaderText = "Data de validade";

                dgvProdutos.Columns["DataHoraCadastro"]!.HeaderText = "Data de cadastro";

                dgvProdutos.Columns["Validade"]!.DefaultCellStyle.Format = "dd/MM/yyyy";

                dgvProdutos.Columns["DataHoraCadastro"]!.DefaultCellStyle.Format = "dd/MM/yyyy";

                foreach (DataGridViewColumn coluna in dgvProdutos.Columns)
                {
                    coluna.SortMode = DataGridViewColumnSortMode.Automatic;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erro ao carregar produtos: {ex.Message}",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void DvgProdutos_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvProdutos.Columns[e.ColumnIndex].Name != "Validade")
                return;

            if (e.Value is not DateTime validade)
                return;

            DateTime hoje = DateTime.Today;

            if (validade.Date < hoje)
            {
                e.CellStyle.ForeColor = Color.Red;
            }
            else if (validade.Date <= hoje.AddDays(7))
            {
                e.CellStyle.ForeColor = Color.DarkOrange;
            }
            else
            {
                e.CellStyle.ForeColor = dgvProdutos.DefaultCellStyle.ForeColor;
            }
        }

        private void BtnEditar_Click(object? sender, EventArgs e)
        {
            if (dgvProdutos.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Selecione um produto para editar.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            int produtoId = Convert.ToInt32(
                dgvProdutos.SelectedRows[0].Cells["Id"].Value
            );

            using ProdutoForm form = new(_fornecedorId, produtoId);

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                CarregarProdutos();
            }
        }

        private void BtnNovo_Click(object? sender, EventArgs e)
        {
            using ProdutoForm form = new(_fornecedorId);

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                CarregarProdutos();
            }
        }
    }
}
