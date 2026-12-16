namespace PonteDourada.Forms
{
    partial class SolicitacoesForm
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
            lblUsuario = new Label();
            lblTitulo = new Label();
            lblFiltro = new Label();
            txtFiltroProduto = new TextBox();
            btnBuscar = new Button();
            btnLimpar = new Button();
            btnOrdenar = new Button();
            btnNovaSolicitacao = new Button();
            dgvSolicitacoes = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvSolicitacoes).BeginInit();
            SuspendLayout();
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(12, 9);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(44, 15);
            lblUsuario.TabIndex = 0;
            lblUsuario.Text = "Cliente";
            lblUsuario.Click += lblUsuario_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(451, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(69, 15);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Solicitações";
            // 
            // lblFiltro
            // 
            lblFiltro.AutoSize = true;
            lblFiltro.Location = new Point(12, 74);
            lblFiltro.Name = "lblFiltro";
            lblFiltro.Size = new Size(50, 15);
            lblFiltro.TabIndex = 2;
            lblFiltro.Text = "Produto";
            lblFiltro.Click += label1_Click;
            // 
            // txtFiltroProduto
            // 
            txtFiltroProduto.Location = new Point(12, 104);
            txtFiltroProduto.Name = "txtFiltroProduto";
            txtFiltroProduto.Size = new Size(354, 23);
            txtFiltroProduto.TabIndex = 3;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(418, 99);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(126, 30);
            btnBuscar.TabIndex = 4;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            // 
            // btnLimpar
            // 
            btnLimpar.Location = new Point(550, 99);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(126, 30);
            btnLimpar.TabIndex = 5;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            // 
            // btnOrdenar
            // 
            btnOrdenar.Location = new Point(814, 97);
            btnOrdenar.Name = "btnOrdenar";
            btnOrdenar.Size = new Size(126, 30);
            btnOrdenar.TabIndex = 6;
            btnOrdenar.Text = "Ordenar";
            btnOrdenar.UseVisualStyleBackColor = true;
            // 
            // btnNovaSolicitacao
            // 
            btnNovaSolicitacao.Location = new Point(814, 490);
            btnNovaSolicitacao.Name = "btnNovaSolicitacao";
            btnNovaSolicitacao.Size = new Size(126, 30);
            btnNovaSolicitacao.TabIndex = 7;
            btnNovaSolicitacao.Text = "Nova solicitação";
            btnNovaSolicitacao.UseVisualStyleBackColor = true;
            // 
            // dgvSolicitacoes
            // 
            dgvSolicitacoes.AllowUserToAddRows = false;
            dgvSolicitacoes.AllowUserToDeleteRows = false;
            dgvSolicitacoes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSolicitacoes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSolicitacoes.Location = new Point(12, 174);
            dgvSolicitacoes.MultiSelect = false;
            dgvSolicitacoes.Name = "dgvSolicitacoes";
            dgvSolicitacoes.ReadOnly = true;
            dgvSolicitacoes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSolicitacoes.Size = new Size(928, 276);
            dgvSolicitacoes.TabIndex = 8;
            // 
            // SolicitacoesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 611);
            Controls.Add(dgvSolicitacoes);
            Controls.Add(btnNovaSolicitacao);
            Controls.Add(btnOrdenar);
            Controls.Add(btnLimpar);
            Controls.Add(btnBuscar);
            Controls.Add(txtFiltroProduto);
            Controls.Add(lblFiltro);
            Controls.Add(lblTitulo);
            Controls.Add(lblUsuario);
            Margin = new Padding(3, 2, 3, 2);
            Name = "SolicitacoesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ponte Dourada - Solicitações";
            ((System.ComponentModel.ISupportInitialize)dgvSolicitacoes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUsuario;
        private Label lblTitulo;
        private Label lblFiltro;
        private TextBox txtFiltroProduto;
        private Button btnBuscar;
        private Button btnLimpar;
        private Button btnOrdenar;
        private Button btnNovaSolicitacao;
        private DataGridView dgvSolicitacoes;
    }
}