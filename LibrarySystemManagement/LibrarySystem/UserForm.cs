using LibrarySystem.Models;
using LibrarySystem.Services;

namespace LibrarySystem;

public class UserForm : Form
{
    private readonly AuthService auth;
    private readonly User user = new();
    private readonly bool isNew;
    private readonly TextBox txtUsername = new() { MaxLength = 20 }, txtFullName = new() { MaxLength = 60 },
                             txtPassword = new() { UseSystemPasswordChar = true },
                             txtConfirm = new() { UseSystemPasswordChar = true };
    private readonly ComboBox cboRole = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ErrorProvider err = new();

    public UserForm(AuthService auth, User? existing = null)
    {
        this.auth = auth;
        isNew = existing == null;
        Text = isNew ? "Add User" : "Edit User";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = MinimizeBox = false;
        ClientSize = new Size(450, isNew ? 350 : 250);

        cboRole.Items.AddRange(new object[] { Roles.Admin, Roles.Librarian });
        cboRole.SelectedItem = existing?.Role ?? Roles.Librarian;
        if (existing != null)
        {
            user.Id = existing.Id; user.IsActive = existing.IsActive;
            txtUsername.Text = existing.Username; txtUsername.ReadOnly = true;   // username never changes
            txtFullName.Text = existing.FullName;
        }

        var btnSave = new Button { Text = "Save" };
        var btnCancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel };
        btnSave.Click += Save;
        AcceptButton = btnSave; CancelButton = btnCancel;

        var t = UI.Table();
        t.ColumnStyles[0].Width = 100;
        UI.Row(t, "Username:", txtUsername);
        UI.Row(t, "Full name:", txtFullName);
        UI.Row(t, "Role:", cboRole);
        if (isNew)
        {
            UI.Row(t, "Password:", txtPassword);
            UI.Row(t, "Confirm:", txtConfirm);
            UI.Row(t, "", new Label { Text = "The user must change it at first login.", AutoSize = true, ForeColor = Color.DimGray });
        }
        UI.Buttons(t, btnSave, btnCancel);
        Controls.Add(t);
        Theme.Apply(this);
    }

    private void Save(object? sender, EventArgs e)
    {
        err.Clear();
        bool ok = true;
        if (string.IsNullOrWhiteSpace(txtUsername.Text)) { err.SetError(txtUsername, "Username is required."); ok = false; }
        if (string.IsNullOrWhiteSpace(txtFullName.Text)) { err.SetError(txtFullName, "Full name is required."); ok = false; }
        if (isNew && txtPassword.Text != txtConfirm.Text) { err.SetError(txtConfirm, "Passwords do not match."); ok = false; }
        if (!ok) return;

        user.Username = txtUsername.Text; user.FullName = txtFullName.Text;
        user.Role = (string)cboRole.SelectedItem!;
        try
        {
            if (isNew) auth.CreateUser(user, txtPassword.Text); else auth.UpdateUser(user);
            DialogResult = DialogResult.OK;
        }
        catch (BusinessException ex) { UI.Warn(ex.Message); }
        catch (Exception ex) { UI.Error(ex); }
    }
}
