using LibrarySystem.Models;
using LibrarySystem.Services;

namespace LibrarySystem;

public class LoginForm : Form
{
    private readonly AuthService auth;
    private readonly TextBox txtUser = new(), txtPass = new() { UseSystemPasswordChar = true };
    private readonly CheckBox chkShow = new() { Text = "Show password", AutoSize = true };
    private readonly Label lblError = new() { ForeColor = Color.Firebrick, AutoSize = true };
    private int attempts;

    public LoginForm(AuthService auth)
    {
        this.auth = auth;
        Text = "Library System - Login";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterScreen;
        MaximizeBox = MinimizeBox = false;
        ClientSize = new Size(400, 360);

        var title = new Label
        {
            Text = "Library Management System", Dock = DockStyle.Top, Height = 80,
            TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI Semibold", 15f)
        };
        chkShow.CheckedChanged += (s, e) => txtPass.UseSystemPasswordChar = !chkShow.Checked;

        var btnLogin = new Button { Text = "Log In" };
        var btnCancel = new Button { Text = "Exit", DialogResult = DialogResult.Cancel };
        btnLogin.Click += Login;
        AcceptButton = btnLogin; CancelButton = btnCancel;

        var t = UI.Table();
        UI.Row(t, "Username:", txtUser);
        UI.Row(t, "Password:", txtPass);
        UI.Row(t, "", chkShow);
        UI.Row(t, "", lblError);
        UI.Buttons(t, btnLogin, btnCancel);
        Controls.Add(t);
        Controls.Add(title);

        Theme.Apply(this);
        title.BackColor = Theme.Moss;       // green header band
        title.ForeColor = Color.White;
    }

    private void Login(object? sender, EventArgs e)
    {
        lblError.Text = "";
        if (string.IsNullOrWhiteSpace(txtUser.Text) || txtPass.Text == "")
        { lblError.Text = "Enter your username and password."; return; }

        try
        {
            User u = auth.Login(txtUser.Text, txtPass.Text);
            if (u.MustChangePassword)
            {
                MessageBox.Show("You must choose a new password before continuing.", "Password Change Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                using var form = new ChangePasswordForm(auth, forced: true);
                if (form.ShowDialog(this) != DialogResult.OK)
                {
                    Session.End();
                    txtPass.Clear();
                    lblError.Text = "A new password is required to continue.";
                    return;
                }
            }
            DialogResult = DialogResult.OK;
        }
        catch (BusinessException ex)
        {
            attempts++;
            txtPass.Clear(); txtPass.Focus();
            lblError.Text = ex.Message;
            if (attempts >= 3)
            {
                UI.Warn("Too many failed attempts. The program will close.");
                DialogResult = DialogResult.Cancel;
            }
        }
        catch (Exception ex) { UI.Error(ex); }
    }
}
