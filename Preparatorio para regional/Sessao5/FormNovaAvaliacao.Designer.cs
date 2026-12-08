namespace Sessao5
{
    partial class FormNovaAvaliacao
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
            dgvAvaliacoes = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvAvaliacoes).BeginInit();
            SuspendLayout();
            // 
            // dgvAvaliacoes
            // 
            dgvAvaliacoes.AllowUserToAddRows = false;
            dgvAvaliacoes.AllowUserToDeleteRows = false;
            dgvAvaliacoes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAvaliacoes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAvaliacoes.Location = new Point(54, 100);
            dgvAvaliacoes.Name = "dgvAvaliacoes";
            dgvAvaliacoes.ReadOnly = true;
            dgvAvaliacoes.RowHeadersVisible = false;
            dgvAvaliacoes.RowHeadersWidth = 51;
            dgvAvaliacoes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAvaliacoes.Size = new Size(1185, 288);
            dgvAvaliacoes.TabIndex = 3;
            // 
            // FormNovaAvaliacao
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1292, 787);
            Controls.Add(dgvAvaliacoes);
            Name = "FormNovaAvaliacao";
            Text = "FormNovaAvaliacao";
            ((System.ComponentModel.ISupportInitialize)dgvAvaliacoes).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private DataGridView dgvAvaliacoes;
    }
}