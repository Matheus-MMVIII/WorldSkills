namespace PonteDourada.Forms
{
    partial class ProdutoForm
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
            cmbTipo = new ComboBox();
            txtNome = new TextBox();
            dtpValidade = new DateTimePicker();
            nudQuantidade = new NumericUpDown();
            numericUpDown1 = new NumericUpDown();
            txtDescricao = new TextBox();
            btnSelecionarFoto = new Button();
            btnSalvar = new Button();
            btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)nudQuantidade).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 19F);
            lblTitulo.Location = new Point(12, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(221, 45);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Novo Produto";
            // 
            // cmbTipo
            // 
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Location = new Point(12, 86);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(314, 28);
            cmbTipo.TabIndex = 1;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(12, 171);
            txtNome.MaxLength = 100;
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(678, 27);
            txtNome.TabIndex = 2;
            txtNome.Text = "Nome do produto";
            // 
            // dtpValidade
            // 
            dtpValidade.CustomFormat = "dd/MM/yyyy";
            dtpValidade.Location = new Point(12, 268);
            dtpValidade.Name = "dtpValidade";
            dtpValidade.ShowCheckBox = true;
            dtpValidade.Size = new Size(314, 27);
            dtpValidade.TabIndex = 3;
            // 
            // nudQuantidade
            // 
            nudQuantidade.Location = new Point(376, 86);
            nudQuantidade.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            nudQuantidade.Name = "nudQuantidade";
            nudQuantidade.Size = new Size(314, 27);
            nudQuantidade.TabIndex = 4;
            // 
            // numericUpDown1
            // 
            numericUpDown1.DecimalPlaces = 2;
            numericUpDown1.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            numericUpDown1.Location = new Point(376, 268);
            numericUpDown1.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(314, 27);
            numericUpDown1.TabIndex = 5;
            numericUpDown1.ThousandsSeparator = true;
            // 
            // txtDescricao
            // 
            txtDescricao.Location = new Point(12, 368);
            txtDescricao.MaxLength = 0;
            txtDescricao.Multiline = true;
            txtDescricao.Name = "txtDescricao";
            txtDescricao.Size = new Size(314, 160);
            txtDescricao.TabIndex = 6;
            // 
            // btnSelecionarFoto
            // 
            btnSelecionarFoto.Location = new Point(547, 417);
            btnSelecionarFoto.Name = "btnSelecionarFoto";
            btnSelecionarFoto.Size = new Size(143, 43);
            btnSelecionarFoto.TabIndex = 7;
            btnSelecionarFoto.Text = "Selediconar Foto";
            btnSelecionarFoto.UseVisualStyleBackColor = true;
            // 
            // btnSalvar
            // 
            btnSalvar.Font = new Font("Segoe UI", 13F);
            btnSalvar.Location = new Point(530, 542);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(160, 56);
            btnSalvar.TabIndex = 8;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Segoe UI", 13F);
            btnCancelar.Location = new Point(324, 542);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(160, 56);
            btnCancelar.TabIndex = 9;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // ProdutoForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(702, 603);
            Controls.Add(btnCancelar);
            Controls.Add(btnSalvar);
            Controls.Add(btnSelecionarFoto);
            Controls.Add(txtDescricao);
            Controls.Add(numericUpDown1);
            Controls.Add(nudQuantidade);
            Controls.Add(dtpValidade);
            Controls.Add(txtNome);
            Controls.Add(cmbTipo);
            Controls.Add(lblTitulo);
            Name = "ProdutoForm";
            Text = "ProdutoForm";
            ((System.ComponentModel.ISupportInitialize)nudQuantidade).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private ComboBox cmbTipo;
        private TextBox txtNome;
        private DateTimePicker dtpValidade;
        private NumericUpDown nudQuantidade;
        private NumericUpDown numericUpDown1;
        private TextBox txtDescricao;
        private Button btnSelecionarFoto;
        private Button btnSalvar;
        private Button btnCancelar;
    }
}