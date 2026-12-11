namespace PonteDourada.Forms
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            lblUsuario = new Label();
            txtUsuario = new TextBox();
            txtSenha = new TextBox();
            lblSenha = new Label();
            btnEntrar = new Button();
            lnkCadastro = new LinkLabel();
            lblMensagem = new Label();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(201, 23);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(122, 20);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "A Ponte Dourada";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Location = new Point(202, 53);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(121, 20);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Acesse sua conta";
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(16, 145);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(59, 20);
            lblUsuario.TabIndex = 2;
            lblUsuario.Text = "Usuário";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(16, 168);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(504, 27);
            txtUsuario.TabIndex = 3;
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(16, 236);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(504, 27);
            txtSenha.TabIndex = 5;
            txtSenha.UseSystemPasswordChar = true;
            // 
            // lblSenha
            // 
            lblSenha.AutoSize = true;
            lblSenha.Location = new Point(16, 213);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(49, 20);
            lblSenha.TabIndex = 4;
            lblSenha.Text = "Senha";
            // 
            // btnEntrar
            // 
            btnEntrar.Location = new Point(16, 306);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(504, 28);
            btnEntrar.TabIndex = 6;
            btnEntrar.Text = "Entrar";
            btnEntrar.UseVisualStyleBackColor = true;
            btnEntrar.Click += btnEntrar_Click;
            // 
            // lnkCadastro
            // 
            lnkCadastro.AutoSize = true;
            lnkCadastro.Location = new Point(220, 352);
            lnkCadastro.Name = "lnkCadastro";
            lnkCadastro.Size = new Size(87, 20);
            lnkCadastro.TabIndex = 7;
            lnkCadastro.TabStop = true;
            lnkCadastro.Text = "Cadastre-se";
            // 
            // lblMensagem
            // 
            lblMensagem.ForeColor = Color.Red;
            lblMensagem.Location = new Point(16, 97);
            lblMensagem.Name = "lblMensagem";
            lblMensagem.Size = new Size(504, 16);
            lblMensagem.TabIndex = 8;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(532, 453);
            Controls.Add(lblMensagem);
            Controls.Add(lnkCadastro);
            Controls.Add(btnEntrar);
            Controls.Add(txtSenha);
            Controls.Add(lblSenha);
            Controls.Add(txtUsuario);
            Controls.Add(lblUsuario);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblTitulo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "A Ponte Dourada";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblUsuario;
        private TextBox txtUsuario;
        private TextBox txtSenha;
        private Label lblSenha;
        private Button btnEntrar;
        private LinkLabel lnkCadastro;
        private Label lblMensagem;
    }
}