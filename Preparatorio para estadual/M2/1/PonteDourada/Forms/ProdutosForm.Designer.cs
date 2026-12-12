namespace PonteDourada.Forms
{
    partial class ProdutosForm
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
            dgvProdutos = new DataGridView();
            btnEditar = new Button();
            btnNovo = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).BeginInit();
            SuspendLayout();
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(45, 25);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(84, 20);
            lblUsuario.TabIndex = 1;
            lblUsuario.Text = "Fornecedor";
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Segoe UI", 19F);
            lblTitulo.Location = new Point(423, 37);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(154, 46);
            lblTitulo.TabIndex = 2;
            lblTitulo.Text = "Produtos";
            // 
            // dgvProdutos
            // 
            dgvProdutos.AllowUserToAddRows = false;
            dgvProdutos.AllowUserToDeleteRows = false;
            dgvProdutos.AllowUserToOrderColumns = true;
            dgvProdutos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProdutos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProdutos.Location = new Point(30, 124);
            dgvProdutos.MultiSelect = false;
            dgvProdutos.Name = "dgvProdutos";
            dgvProdutos.ReadOnly = true;
            dgvProdutos.RowHeadersWidth = 51;
            dgvProdutos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProdutos.Size = new Size(900, 600);
            dgvProdutos.TabIndex = 3;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(676, 742);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(113, 39);
            btnEditar.TabIndex = 4;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            // 
            // btnNovo
            // 
            btnNovo.Location = new Point(817, 742);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(113, 39);
            btnNovo.TabIndex = 5;
            btnNovo.Text = "Novo";
            btnNovo.UseVisualStyleBackColor = true;
            // 
            // ProdutosForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(957, 813);
            Controls.Add(btnNovo);
            Controls.Add(btnEditar);
            Controls.Add(dgvProdutos);
            Controls.Add(lblTitulo);
            Controls.Add(lblUsuario);
            Name = "ProdutosForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ponte Dourada - Produtos";
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUsuario;
        private Label lblTitulo;
        private DataGridView dgvProdutos;
        private Button btnEditar;
        private Button btnNovo;
    }
}