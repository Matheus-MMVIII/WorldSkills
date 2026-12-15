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
            nudValor = new NumericUpDown();
            txtDescricao = new TextBox();
            btnSelecionarFoto = new Button();
            btnSalvar = new Button();
            btnCancelar = new Button();
            picFoto = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)nudQuantidade).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudValor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picFoto).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 19F);
            lblTitulo.Location = new Point(10, 7);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(176, 36);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Novo Produto";
            // 
            // cmbTipo
            // 
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Location = new Point(10, 64);
            cmbTipo.Margin = new Padding(3, 2, 3, 2);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(275, 23);
            cmbTipo.TabIndex = 1;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(10, 128);
            txtNome.Margin = new Padding(3, 2, 3, 2);
            txtNome.MaxLength = 100;
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(594, 23);
            txtNome.TabIndex = 2;
            txtNome.Text = "Nome do produto";
            // 
            // dtpValidade
            // 
            dtpValidade.CustomFormat = "dd/MM/yyyy";
            dtpValidade.Location = new Point(10, 201);
            dtpValidade.Margin = new Padding(3, 2, 3, 2);
            dtpValidade.Name = "dtpValidade";
            dtpValidade.ShowCheckBox = true;
            dtpValidade.Size = new Size(275, 23);
            dtpValidade.TabIndex = 3;
            // 
            // nudQuantidade
            // 
            nudQuantidade.Location = new Point(329, 64);
            nudQuantidade.Margin = new Padding(3, 2, 3, 2);
            nudQuantidade.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            nudQuantidade.Name = "nudQuantidade";
            nudQuantidade.Size = new Size(275, 23);
            nudQuantidade.TabIndex = 4;
            // 
            // nudValor
            // 
            nudValor.DecimalPlaces = 2;
            nudValor.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            nudValor.Location = new Point(329, 201);
            nudValor.Margin = new Padding(3, 2, 3, 2);
            nudValor.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            nudValor.Name = "nudValor";
            nudValor.Size = new Size(275, 23);
            nudValor.TabIndex = 5;
            nudValor.ThousandsSeparator = true;
            // 
            // txtDescricao
            // 
            txtDescricao.Location = new Point(10, 276);
            txtDescricao.Margin = new Padding(3, 2, 3, 2);
            txtDescricao.MaxLength = 0;
            txtDescricao.Multiline = true;
            txtDescricao.Name = "txtDescricao";
            txtDescricao.Size = new Size(275, 121);
            txtDescricao.TabIndex = 6;
            // 
            // btnSelecionarFoto
            // 
            btnSelecionarFoto.Location = new Point(479, 313);
            btnSelecionarFoto.Margin = new Padding(3, 2, 3, 2);
            btnSelecionarFoto.Name = "btnSelecionarFoto";
            btnSelecionarFoto.Size = new Size(125, 32);
            btnSelecionarFoto.TabIndex = 7;
            btnSelecionarFoto.Text = "Selediconar Foto";
            btnSelecionarFoto.UseVisualStyleBackColor = true;
            // 
            // btnSalvar
            // 
            btnSalvar.Font = new Font("Segoe UI", 13F);
            btnSalvar.Location = new Point(464, 406);
            btnSalvar.Margin = new Padding(3, 2, 3, 2);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(140, 42);
            btnSalvar.TabIndex = 8;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Segoe UI", 13F);
            btnCancelar.Location = new Point(284, 406);
            btnCancelar.Margin = new Padding(3, 2, 3, 2);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(140, 42);
            btnCancelar.TabIndex = 9;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // picFoto
            // 
            picFoto.BorderStyle = BorderStyle.FixedSingle;
            picFoto.Location = new Point(329, 276);
            picFoto.Name = "picFoto";
            picFoto.Size = new Size(144, 121);
            picFoto.SizeMode = PictureBoxSizeMode.Zoom;
            picFoto.TabIndex = 10;
            picFoto.TabStop = false;
            // 
            // ProdutoForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(614, 452);
            Controls.Add(picFoto);
            Controls.Add(btnCancelar);
            Controls.Add(btnSalvar);
            Controls.Add(btnSelecionarFoto);
            Controls.Add(txtDescricao);
            Controls.Add(nudValor);
            Controls.Add(nudQuantidade);
            Controls.Add(dtpValidade);
            Controls.Add(txtNome);
            Controls.Add(cmbTipo);
            Controls.Add(lblTitulo);
            Margin = new Padding(3, 2, 3, 2);
            Name = "ProdutoForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ProdutoForm";
            ((System.ComponentModel.ISupportInitialize)nudQuantidade).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudValor).EndInit();
            ((System.ComponentModel.ISupportInitialize)picFoto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private ComboBox cmbTipo;
        private TextBox txtNome;
        private DateTimePicker dtpValidade;
        private NumericUpDown nudQuantidade;
        private NumericUpDown nudValor;
        private TextBox txtDescricao;
        private Button btnSelecionarFoto;
        private Button btnSalvar;
        private Button btnCancelar;
        private PictureBox picFoto;
    }
}