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
    }
}
