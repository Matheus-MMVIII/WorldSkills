using PonteDourada.Models;
using PonteDourada.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PonteDourada.Forms
{
    public partial class ProdutoForm : Form
    {

        private readonly int _fornecedorId;
        private readonly int? _produtoId;
        private byte[]? _fotoBytes;

        public ProdutoForm()
        {
            InitializeComponent();

            Load += ProdutoForm_Load;

            btnSalvar.Click += BtnSalvar_Click;
            btnSelecionarFoto.Click += BtnSelecionarFoto_Click;

            btnCancelar.DialogResult = DialogResult.Cancel;

            AcceptButton = btnSalvar;
            CancelButton = btnCancelar;
        }

        public ProdutoForm(int fornecedorId, int? produtoId = null) : this()
        {
            _fornecedorId = fornecedorId;
            _produtoId = produtoId;
        }

        private void ProdutoForm_Load(object? sender, EventArgs e)
        {
            Text = _produtoId.HasValue ? "Editar produto" : "Novo produto";

            lblTitulo.Text = Text;

            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;

            txtNome.MaxLength = 100;

            dtpValidade.Format = DateTimePickerFormat.Custom;
            dtpValidade.CustomFormat = "dd/MM/yyyy";
            dtpValidade.ShowCheckBox = false;
            dtpValidade.Checked = false;

            nudQuantidade.Minimum = 0;
            nudQuantidade.Maximum = 1000000;

            nudValor.Minimum = 0;
            nudValor.Maximum = 10000000;
            nudValor.DecimalPlaces = 2;
            nudValor.Increment = 0.01m;

            picFoto.SizeMode = PictureBoxSizeMode.Zoom;

            CarregarTipos();

            if(_produtoId.HasValue)
            {
                CarregarProduto();
            }
        }

        private void CarregarTipos()
        {
            ProdutoRepository repository = new();

            cmbTipo.DataSource = repository.ListarTipos();
            cmbTipo.DisplayMember = "Nome";
            cmbTipo.ValueMember = "Id";
            cmbTipo.SelectedIndex = -1;
        }

        private void CarregarProduto()
        {
            ProdutoRepository repository = new();

            Produto? produto = repository.BuscarPorId(_produtoId!.Value, _fornecedorId);

            if (produto == null)
            {
                MessageBox.Show("Produto não encontrado.");

                Close();
                return;
            }

            txtNome.Text = produto.Nome;

            cmbTipo.SelectedValue = produto.TipoId;

            dtpValidade.Value = produto.Validade;
            dtpValidade.Checked = true;

            nudValor.Value = Math.Min(
                Math.Max((decimal)produto.Valor, nudValor.Minimum),
                nudValor.Maximum);

            nudQuantidade.Value = Math.Min(
                Math.Max((decimal)produto.Estoque, nudQuantidade.Minimum),
                nudQuantidade.Maximum);

            txtDescricao.Text = produto.Descricao;

            _fotoBytes = produto.Foto;

            ExibirFoto();
        }

        private void BtnSelecionarFoto_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog dialog = new();

            dialog.Filter = "Imagens|*.jpg;*.jpeg;*.png;*.bmp";

            dialog.Title = "Selecionar foto do produto";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                return;
            }

            _fotoBytes = File.ReadAllBytes(dialog.FileName);

            ExibirFoto();
        }

        private void ExibirFoto()
        {
            if (_fotoBytes == null || _fotoBytes.Length == 0)
            {
                picFoto.Image = null;
                return;
            }

            using MemoryStream stream = new(_fotoBytes);
            using Image imagem = Image.FromStream(stream);

            Image novaImagem = new Bitmap(imagem);

            picFoto.Image?.Dispose();
            picFoto.Image = novaImagem;
        }

        private void BtnSalvar_Click(object? sender, EventArgs e)
        {
            List<string> erros = new();

            if (cmbTipo.SelectedValue == null)
                erros.Add("Selecione um tipo de produto.");

            if (string.IsNullOrWhiteSpace(txtNome.Text))
                erros.Add("Informe o nome do produto.");

            if (!dtpValidade.Checked)
                erros.Add("Informe a data de validade.");
            else if (dtpValidade.Value.Date <= DateTime.Today)
                erros.Add("A validade precisa ser uma data futura.");

            if (nudQuantidade.Value <= 0)
                erros.Add("A quantidade deve ser maior que zero.");

            if (nudValor.Value <= 0)
                erros.Add("O valor deve ser maior que zero.");

            string descricao = txtDescricao.Text.Trim();

            if (descricao.Length < 20 || descricao.Length > 50)
                erros.Add("A descrição deve ter entre 20 e 50 caracteres.");

            if (erros.Count > 0)
            {
                MessageBox.Show(
                    string.Join(Environment.NewLine, erros), "Verifique os dados",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }

            try
            {
                ProdutoRepository repository = new();

                string nome = txtNome.Text.Trim();

                if (repository.ExisteNome(nome, _fornecedorId, _produtoId))
                {
                    MessageBox.Show("Você já possui um produto com esse nome.",
                        "Nome duplicado",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    return;
                }

                Produto produto = new()
                {
                    Id = _produtoId ?? 0,
                    Nome = nome,
                    TipoId = Convert.ToInt32(cmbTipo.SelectedValue),
                    FornecedorId = _fornecedorId,
                    Validade = dtpValidade.Value.Date,
                    Valor = (double)nudValor.Value,
                    Estoque = (int)nudQuantidade.Value,
                    Descricao = descricao,
                    Foto = _fotoBytes
                };

                if (_produtoId.HasValue)
                    repository.Atuaizar(produto);
                else
                    repository.Inserir(produto);

                MessageBox.Show("Produto salvo com sucesso!",
                    "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar produto: {ex.Message}",
                    "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
