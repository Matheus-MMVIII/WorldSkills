using Microsoft.Data.SqlClient;
using Sessao5.Data;

namespace Sessao5;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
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
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        Conectar = new Button();
        SuspendLayout();
        // 
        // Conectar
        // 
        Conectar.Location = new Point(323, 199);
        Conectar.Name = "Conectar";
        Conectar.Size = new Size(94, 29);
        Conectar.TabIndex = 0;
        Conectar.Text = "Conectar";
        Conectar.UseVisualStyleBackColor = true;
        Conectar.Click += btnTestarConexao_Click;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(Conectar);
        Name = "Form1";
        Text = "Form1";
        ResumeLayout(false);
    }

    #endregion
    private void btnTestarConexao_Click(object sender, EventArgs e)
    {
        try
        {
            using (SqlConnection connection = Database.GetConnection())
            {
                connection.Open();

                MessageBox.Show("Conexão com o banco realizada!");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Erro ao conectar com o banco:\n{ex.Message}"
            );
        }
    }

    private Button Conectar;
}
