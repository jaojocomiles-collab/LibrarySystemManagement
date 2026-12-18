using LibrarySystem.Models;
using LibrarySystem.Services;

namespace LibrarySystem;

public class BookForm : Form
{
    private readonly LibraryService service;
    private readonly Book book = new();   // a copy, so Cancel never changes the grid's object
    private readonly TextBox txtIsbn = new(), txtTitle = new() { MaxLength = 100 }, txtAuthor = new() { MaxLength = 80 };
    private readonly ComboBox cboCategory = new() { DropDownStyle = ComboBoxStyle.DropDown };
    private readonly NumericUpDown nudCopies = new() { Minimum = 1, Maximum = 1000, Value = 1 };
    private readonly ErrorProvider err = new();

    public BookForm(LibraryService service, Book? existing = null)
    {
        this.service = service;
        Text = existing == null ? "Add Book" : "Edit Book";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = MinimizeBox = false;
        ClientSize = new Size(440, 310);

        cboCategory.Items.AddRange(new object[] { "Fiction", "Non-Fiction", "Science", "Technology", "History", "Reference", "Others" });
        if (existing != null)
        {
            book.Id = existing.Id;
            txtIsbn.Text = existing.Isbn; txtTitle.Text = existing.Title; txtAuthor.Text = existing.Author;
            cboCategory.Text = existing.Category; nudCopies.Value = existing.Copies;
        }

        var btnSave = new Button { Text = "Save" };
        var btnCancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel };
        btnSave.Click += Save;
        AcceptButton = btnSave; CancelButton = btnCancel;

        var t = UI.Table();
        UI.Row(t, "ISBN:", txtIsbn); UI.Row(t, "Title:", txtTitle); UI.Row(t, "Author:", txtAuthor);
        UI.Row(t, "Category:", cboCategory); UI.Row(t, "Copies:", nudCopies);
        UI.Buttons(t, btnSave, btnCancel);
        Controls.Add(t);
        Theme.Apply(this);
    }

    private void Save(object? sender, EventArgs e)
    {
        err.Clear();
        bool ok = true;
        foreach (var (box, msg) in new[] { (txtIsbn, "ISBN is required."), (txtTitle, "Title is required."), (txtAuthor, "Author is required.") })
            if (string.IsNullOrWhiteSpace(box.Text)) { err.SetError(box, msg); ok = false; }
        if (!ok) return;

        book.Isbn = txtIsbn.Text; book.Title = txtTitle.Text; book.Author = txtAuthor.Text;
        book.Category = cboCategory.Text; book.Copies = (int)nudCopies.Value;

        try
        {
            service.SaveBook(book);              // business rules run here
            DialogResult = DialogResult.OK;      // closes the dialog
        }
        catch (BusinessException ex) { UI.Warn(ex.Message); }
        catch (Exception ex) { UI.Error(ex); }
    }
}
