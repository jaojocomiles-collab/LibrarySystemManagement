using LibrarySystem.Services;

namespace LibrarySystem;

public class ChangePasswordForm : Form
{
    private readonly AuthService auth;
    private readonly TextBox txtCurrent = new() { UseSystemPasswordChar = true },
                             txtNew = new() { UseSystemPasswordChar = true },
                             txtConfirm = new() { UseSystemPasswordChar = true };
    private readonly ErrorProvider err = new();

    public ChangePasswordForm(AuthService auth, bool forced = false)
    {
        this.auth = auth;
        Text = forced ? "Choose a New Password" : "Change Password";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = MinimizeBox = false;
        ClientSize = new Size(450, 290);

        var btnSave = new Button { Text = "Save" };
        var btnCancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel };
        btnSave.Click += Save;
        AcceptButton = btnSave; CancelButton = btnCancel;

        var t = UI.Table();
        t.ColumnStyles[0].Width = 110;
        UI.Row(t, "Current:", txtCurrent);
        UI.Row(t, "New password:", txtNew);
        UI.Row(t, "Confirm:", txtConfirm);
        UI.Row(t, "", new Label { Text = "At least 8 characters, with letters and numbers.", AutoSize = true, ForeColor = Color.DimGray });
        UI.Buttons(t, btnSave, btnCancel);
        Controls.Add(t);
        Theme.Apply(this);
    }

    private void Save(object? sender, EventArgs e)
    {
        err.Clear();
        bool ok = true;
        if (txtCurrent.Text == "") { err.SetError(txtCurrent, "Enter your current password."); ok = false; }
        if (txtNew.Text == "") { err.SetError(txtNew, "Enter a new password."); ok = false; }
        if (txtNew.Text != txtConfirm.Text) { err.SetError(txtConfirm, "Passwords do not match."); ok = false; }
        if (!ok) return;

        try
        {
            auth.ChangePassword(txtCurrent.Text, txtNew.Text);
            DialogResult = DialogResult.OK;
        }
        catch (BusinessException ex) { UI.Warn(ex.Message); }
        catch (Exception ex) { UI.Error(ex); }
    }
}
