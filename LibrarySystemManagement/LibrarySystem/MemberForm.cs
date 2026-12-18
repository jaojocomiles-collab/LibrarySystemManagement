using LibrarySystem.Models;
using LibrarySystem.Services;

namespace LibrarySystem;

public class MemberForm : Form
{
    private readonly LibraryService service;
    private readonly Member member = new();
    private readonly TextBox txtName = new() { MaxLength = 80 }, txtEmail = new() { MaxLength = 80 }, txtPhone = new() { MaxLength = 20 };
    private readonly ErrorProvider err = new();

    public MemberForm(LibraryService service, Member? existing = null)
    {
        this.service = service;
        Text = existing == null ? "Add Member" : "Edit Member";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = MinimizeBox = false;
        ClientSize = new Size(440, 250);

        if (existing != null)
        {
            member.Id = existing.Id; member.JoinedOn = existing.JoinedOn;
            txtName.Text = existing.FullName; txtEmail.Text = existing.Email; txtPhone.Text = existing.Phone;
        }

        var btnSave = new Button { Text = "Save" };
        var btnCancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel };
        btnSave.Click += Save;
        AcceptButton = btnSave; CancelButton = btnCancel;

        var t = UI.Table();
        UI.Row(t, "Full name:", txtName); UI.Row(t, "Email:", txtEmail); UI.Row(t, "Phone:", txtPhone);
        UI.Buttons(t, btnSave, btnCancel);
        Controls.Add(t);
        Theme.Apply(this);
    }

    private void Save(object? sender, EventArgs e)
    {
        err.Clear();
        bool ok = true;
        if (string.IsNullOrWhiteSpace(txtName.Text)) { err.SetError(txtName, "Name is required."); ok = false; }
        if (!txtEmail.Text.Contains('@') || !txtEmail.Text.Contains('.')) { err.SetError(txtEmail, "Enter a valid email address."); ok = false; }
        if (!ok) return;

        member.FullName = txtName.Text; member.Email = txtEmail.Text; member.Phone = txtPhone.Text;
        try
        {
            service.SaveMember(member);
            DialogResult = DialogResult.OK;
        }
        catch (BusinessException ex) { UI.Warn(ex.Message); }
        catch (Exception ex) { UI.Error(ex); }
    }
}
