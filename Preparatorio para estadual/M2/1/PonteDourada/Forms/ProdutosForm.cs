using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using PonteDourada.Models;

namespace PonteDourada.Forms
{
    public partial class ProdutosForm : Form
    {
        public ProdutosForm()
        {
            InitializeComponent();
        }

        public ProdutosForm(Usuario usuario) : this()
        {
            lblUsuario.Text = $"Fornecedor: {usuario.Login}";
        }
    }
}
