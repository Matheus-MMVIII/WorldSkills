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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            lblMensagem.Text = "";

            string login = txtUsuario.Text.Trim();

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                lblMensagem.Text = "Preencha usuário e senha.";
                return;
            }

            try
            {
                UsuarioRepository repository = new();

                Usuario? usuario = repository.BuscarPorLogin(login);

                if (usuario == null)
                {
                    lblMensagem.Text = "Usuário não encontrado.";
                    return;
                }

                MessageBox.Show(
                    $"Usuário encontrado!\nPerfil: {usuario.Perfil}",
                    "Consulta realizada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erro ao consultar usuário: {ex.Message}",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
