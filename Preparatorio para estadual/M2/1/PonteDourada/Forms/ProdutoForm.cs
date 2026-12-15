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
            if (_fotoBytes == null)
            {
                picFoto.Image = null;
                return;
            }

            using MemoryStream stream = new(_fotoBytes);
            using Image imagem = Image.FromStream(stream);

            picFoto.Image?.Dispose();
            picFoto.Image = new Bitmap(imagem);
        }
    }
}
