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
            SuspendLayout();
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(355, 24);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(84, 20);
            lblUsuario.TabIndex = 0;
            lblUsuario.Text = "Fornecedor";
            // 
            // SolicitacoesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblUsuario);
            Name = "SolicitacoesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ponte Dourada - Solicitações";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUsuario;
    }
}