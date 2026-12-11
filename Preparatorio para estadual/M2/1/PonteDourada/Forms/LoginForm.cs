using PonteDourada.Models;
using PonteDourada.Services;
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
            string senha = txtSenha.Text;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(senha))
            {
                lblMensagem.Text = "Preencha usuário e senha.";
                return;
            }

            try
            {
                AutenticacaoService service = new();

                var usuario = service.Autenticar(login, senha);

                if (usuario == null)
                {
                    lblMensagem.Text = "Usuário ou senha inválidos.";
                    return;
                }

                switch (usuario.Perfil)
                {
                    case "Fornecedor":

                        ProdutosForm produtosForm = new(usuario);

                        produtosForm.FormClosed += (s, args) => Close();

                        produtosForm.Show();
                        Hide();

                        break;

                    case "Cliente":

                        SolicitacoesForm solicitacoesForm = new(usuario);

                        solicitacoesForm.FormClosed += (s, args) => Close();

                        solicitacoesForm.Show();
                        Hide();

                        break;

                    default:

                        lblMensagem.Text = "Perfil de usuário inválido.";
                        break;
                }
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
