using LibrarySystem.Models;
using LibrarySystem.Services;

namespace LibrarySystem;

public class UsersForm : Form
{
    private readonly AuthService auth;
    private readonly DataGridView dgv = UI.Grid();

    public UsersForm(AuthService auth)
    {
        this.auth = auth;
        Text = "Manage Users";
        ClientSize = new Size(720, 400);
        MinimumSize = new Size(640, 300);
        StartPosition = FormStartPosition.CenterParent;
        Padding = new Padding(16, 10, 16, 10);

        dgv.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditUser(); };
        Controls.Add(dgv);
        Controls.Add(UI.Bar(
            UI.Btn("Add", (s, e) => AddUser()), UI.Btn("Edit", (s, e) => EditUser()),
            UI.Btn("Reset Password", (s, e) => ResetPassword()), UI.Btn("Enable / Disable", (s, e) => Toggle()),
            UI.Btn("Delete", (s, e) => DeleteUser(), true)));
        Theme.Apply(this);
        Load += (s, e) => LoadUsers();
    }

    private void LoadUsers()
    {
        try { UI.Bind(dgv, auth.GetUsers()); }
        catch (BusinessException ex) { UI.Warn(ex.Message); }
    }

    private User? Pick()
    {
        var u = UI.Selected<User>(dgv);
        if (u == null) UI.Warn("Select a user first.");
        return u;
    }

    private void Do(Action action)
    {
        try { action(); LoadUsers(); }
        catch (BusinessException ex) { UI.Warn(ex.Message); }
        catch (Exception ex) { UI.Error(ex); }
    }

    private void AddUser()
    {
        using var form = new UserForm(auth);
        if (form.ShowDialog(this) == DialogResult.OK) LoadUsers();
    }

    private void EditUser()
    {
        if (Pick() is not User u) return;
        using var form = new UserForm(auth, u);
        if (form.ShowDialog(this) == DialogResult.OK) LoadUsers();
    }

    private void ResetPassword()
    {
        if (Pick() is not User u) return;
        if (MessageBox.Show($"Reset the password of {u.Username}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        Do(() =>
        {
            string temp = auth.ResetPassword(u.Id);
            MessageBox.Show($"Temporary password for {u.Username}:\n\n{temp}\n\n" +
                "They must choose a new password at next login. It will not be shown again.",
                "Password Reset", MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
    }

    private void Toggle()
    {
        if (Pick() is not User u) return;
        Do(() => auth.SetActive(u.Id, !u.IsActive));
    }

    private void DeleteUser()
    {
        if (Pick() is not User u) return;
        if (MessageBox.Show($"Delete user {u.Username}?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        Do(() => auth.DeleteUser(u.Id));
    }
}
