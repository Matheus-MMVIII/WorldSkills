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
    public partial class SolicitacoesForm : Form
    {
        public SolicitacoesForm()
        {
            InitializeComponent();
        }

        public SolicitacoesForm(Usuario usuario) : this()
        {
            lblUsuario.Text = $"Cliente: {usuario.Login}";
        }
    }
}
