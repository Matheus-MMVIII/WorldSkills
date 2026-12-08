

namespace PonteDourada.Desktop.Forms;

public class LoginForm : Form
{
    private readonly TextBox txtUser;
    private readonly TextBox txtPassword;
    private readonly Button btnEnter;
    private readonly LinkLabel linkRegistrer;

    public int UserId { get; private set; }
    public string Profile { get; private set; } = "";

    public LoginForm()
    {
        Text = "Ponte Dourada - Login";
        Size = new Size(450, 520);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        BackColor = Color.FromArgb(245, 248, 252);
        Font = new Font("Segoe UI", 10);

        Panel panel = new Panel
        {
            Size = new Size(360, 420),
            Location = new Point(37, 35),
            BackColor = Color.White
        };

        Controls.Add(panel);

        Label title = new Label
        {
            Text = "Ponte Dourada",
            Font = new Font("Segoe UI", 23, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(20, 35),
            Size = new Size(320, 45)
        };

        panel.Controls.Add(title);

        Label subtitle = new Label
        {
            Text = "Acesse sua conta",
            ForeColor = Color.Gray,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(20, 82),
            Size = new Size(320, 30)
        };

        panel.Controls.Add(subtitle);

        Label lblUser = new Label
        {
            Text = "Usuário",
            Location = new Point(35, 140),
            Size = new Size(290, 25)
        };

        panel.Controls.Add(lblUser);

        txtUser = new TextBox
        {
            Location = new Point(35, 168),
            Size = new Size(290, 35),
            Font = new Font("Segoe UI", 11)
        };

        panel.Controls.Add(txtUser);

        Label lblPassword = new Label
        {
            Text = "Senha",
            Location = new Point(35, 220),
            Size = new Size(290, 25)
        };

        panel.Controls.Add(lblPassword);

        txtPassword = new TextBox
        {
            Location = new Point(35, 248),
            Size = new Size(290, 35),
            Font = new Font("Segoe UI", 11),
            UseSystemPasswordChar = true
        };

        panel.Controls.Add(txtPassword);

        linkRegistrer = new LinkLabel
        {
            Text = "Cadastre-se",
            Location = new Point(35, 310),
            Size = new Size(290, 25),
            TextAlign = ContentAlignment.MiddleCenter,
            LinkColor = Color.FromArgb(30, 100, 160)
        };

        linkRegistrer.LinkClicked += (s, e) =>
        {
            MessageBox.Show(
                "Aqui será aberta a tela de cadastro.",
                "Cadastro"
            );
        };

        panel.Controls.Add(linkRegistrer);

        btnEnter = new Button
        {
            Text = "Entrar",
            Location = new Point(35, 350),
            Size = new Size(290, 45),
            BackColor = Color.FromArgb(30, 100, 160),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            Cursor = Cursors.Hand
        };

        btnEnter.FlatAppearance.BorderSize = 0;
        btnEnter.Click += BtnEnter_Click;

        panel.Controls.Add(btnEnter);

        AcceptButton = btnEnter;
    }

    private void BtnEnter_Click(object? sender, EventArgs e)
    {
        
    }
}