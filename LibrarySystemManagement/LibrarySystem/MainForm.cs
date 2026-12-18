using LibrarySystem.Models;
using LibrarySystem.Services;

namespace LibrarySystem;

public class MainForm : Form
{
    private readonly LibraryService service = new();
    private readonly AuthService auth = new();
    private readonly ReportService reports = new();
    private bool loggedOut;

    public bool WasLoggedOut() => loggedOut;   // Program.cs asks this after the window closes

    private readonly DataGridView dgvBooks = UI.Grid(), dgvMembers = UI.Grid(), dgvLoans = UI.Grid();
    private readonly TextBox txtBookSearch = new() { PlaceholderText = "Title, author or ISBN", Width = 240 };
    private readonly TextBox txtMemberSearch = new() { PlaceholderText = "Name or email", Width = 240 };
    private readonly ComboBox cboMember = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 190 };
    private readonly ComboBox cboBook = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 280 };
    private readonly CheckBox chkActive = new() { Text = "Active loans only", AutoSize = true, Checked = true };
    private readonly ToolStripStatusLabel lblStatus = new("Ready") { Spring = true, TextAlign = ContentAlignment.MiddleLeft };
    private readonly ToolStripStatusLabel lblClock = new();
    private readonly System.Windows.Forms.Timer tmrClock = new() { Interval = 1000 };

    private readonly List<Panel> pages = new();       // Books, Members, Borrow/Return
    private readonly List<Button> navButtons = new(); // sidebar buttons, one per page

    public MainForm()
    {
        Text = $"Library Management System - {Session.Current?.FullName} ({Session.Current?.Role})";
        ClientSize = new Size(1040, 620);
        MinimumSize = new Size(900, 500);
        StartPosition = FormStartPosition.CenterScreen;

        txtBookSearch.TextChanged += (s, e) => RefreshBooks();
        dgvBooks.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditBook(); };
        txtMemberSearch.TextChanged += (s, e) => RefreshMembers();
        dgvMembers.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditMember(); };
        chkActive.CheckedChanged += (s, e) => RefreshLoans();
        dgvLoans.CellFormatting += dgvLoans_CellFormatting;

        // ----- pages (only one is visible at a time) -----
        var content = new Panel { Dock = DockStyle.Fill };
        AddPage(content, "Books", dgvBooks, UI.Bar(UI.Lbl("Search"), txtBookSearch,
            UI.Btn("Add", (s, e) => AddBook()), UI.Btn("Edit", (s, e) => EditBook()),
            UI.Btn("Delete", (s, e) => DeleteBook(), true)));
        AddPage(content, "Members", dgvMembers, UI.Bar(UI.Lbl("Search"), txtMemberSearch,
            UI.Btn("Add", (s, e) => AddMember()), UI.Btn("Edit", (s, e) => EditMember()),
            UI.Btn("Delete", (s, e) => DeleteMember(), true)));
        AddPage(content, "Borrow / Return", dgvLoans, UI.Bar(UI.Lbl("Member"), cboMember, UI.Lbl("Book"), cboBook,
            UI.Btn("Borrow", (s, e) => Borrow()), UI.Btn("Return Selected", (s, e) => ReturnBook(), true), chkActive));

        // ----- sidebar -----
        var sidebar = new Panel { Dock = DockStyle.Left, Width = 200, BackColor = Theme.Moss, Tag = "nostyle" };
        var lblUser = new Label
        {
            Dock = DockStyle.Bottom, Height = 70, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(24, 0, 0, 0),
            ForeColor = Theme.LightMid, Text = $"{Session.Current?.FullName}\n{Session.Current?.Role}"
        };
        var lblBrand = new Label
        {
            Text = "Library", Dock = DockStyle.Top, Height = 90, TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(24, 0, 0, 0), ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 17f)
        };
        sidebar.Controls.Add(lblUser);
        for (int i = navButtons.Count - 1; i >= 0; i--) sidebar.Controls.Add(navButtons[i]);   // Dock=Top stacks last-added first
        sidebar.Controls.Add(lblBrand);

        var status = new StatusStrip();
        status.Items.AddRange(new ToolStripItem[] { lblStatus, lblClock });

        var menu = BuildMenu();
        MainMenuStrip = menu;

        // Fill first, edge-docked controls after it (see Topic 8: docking order)
        Controls.Add(content);
        Controls.Add(sidebar);
        Controls.Add(status);
        Controls.Add(menu);

        Theme.Apply(this);
        ShowPage(0);

        tmrClock.Tick += (s, e) => lblClock.Text = DateTime.Now.ToString("hh:mm:ss tt");
        Load += (s, e) => { RefreshAll(); tmrClock.Start(); };
    }

    // ================= UI construction =================
    private void AddPage(Panel host, string title, Control grid, Control bar)
    {
        var page = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24, 16, 24, 16), Visible = false };
        page.Controls.Add(grid);
        page.Controls.Add(bar);
        host.Controls.Add(page);
        pages.Add(page);

        int index = pages.Count - 1;
        var nav = new Button
        {
            Text = title, Tag = "nav", Dock = DockStyle.Top, Height = 48, FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(24, 0, 0, 0),
            ForeColor = Color.White, BackColor = Theme.Moss, UseVisualStyleBackColor = false, Cursor = Cursors.Hand
        };
        nav.FlatAppearance.BorderSize = 0;
        nav.FlatAppearance.MouseOverBackColor = Theme.MossHover;
        nav.FlatAppearance.MouseDownBackColor = Theme.MossDark;
        nav.Click += (s, e) => ShowPage(index);
        navButtons.Add(nav);
    }

    private void ShowPage(int index)
    {
        for (int i = 0; i < pages.Count; i++)
        {
            pages[i].Visible = i == index;
            navButtons[i].BackColor = i == index ? Theme.MossDark : Theme.Moss;   // active page is darker
        }
    }

    private MenuStrip BuildMenu()
    {
        var file = new ToolStripMenuItem("&File");
        file.DropDownItems.Add(new ToolStripMenuItem("&Refresh", null, (s, e) => RefreshAll(), Keys.F5));
        file.DropDownItems.Add(new ToolStripMenuItem("&Change Password...", null, (s, e) => ChangeOwnPassword()));
        file.DropDownItems.Add(new ToolStripSeparator());
        file.DropDownItems.Add(new ToolStripMenuItem("&Log Out", null, (s, e) => LogOut()));
        file.DropDownItems.Add(new ToolStripMenuItem("E&xit", null, (s, e) => Close()));

        var report = new ToolStripMenuItem("&Reports", null, (s, e) => OpenReports(), Keys.Control | Keys.R);

        var admin = new ToolStripMenuItem("&Admin") { Visible = Session.IsAdmin };   // hidden for librarians
        admin.DropDownItems.Add(new ToolStripMenuItem("Manage &Users...", null, (s, e) => OpenUsers()));

        var help = new ToolStripMenuItem("&Help");
        help.DropDownItems.Add(new ToolStripMenuItem("&About", null, (s, e) =>
            MessageBox.Show("Library Management System v1.2\nC# Windows Forms + SQLite\nCreated by: Your Name",
                "About", MessageBoxButtons.OK, MessageBoxIcon.Information)));

        var menu = new MenuStrip();
        menu.Items.AddRange(new ToolStripItem[] { file, report, admin, help });
        return menu;
    }

    // ================= Account / Reports / Admin =================
    private void ChangeOwnPassword()
    {
        using var form = new ChangePasswordForm(auth);
        if (form.ShowDialog(this) == DialogResult.OK) Status("Password changed.");
    }

    private void LogOut()
    {
        if (MessageBox.Show("Log out now?", "Log Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        loggedOut = true;
        Session.End();
        Close();
    }

    private void OpenReports() { using var form = new ReportForm(reports); form.ShowDialog(this); }
    private void OpenUsers() { using var form = new UsersForm(auth); form.ShowDialog(this); }

    // ================= Refresh =================
    private void RefreshAll() { RefreshBooks(); RefreshMembers(); RefreshLoans(); }

    private void RefreshBooks()
    {
        UI.Bind(dgvBooks, service.GetBooks(txtBookSearch.Text), "Id");
        lblStatus.Text = $"{dgvBooks.RowCount} book(s) shown.";
    }

    private void RefreshMembers() => UI.Bind(dgvMembers, service.GetMembers(txtMemberSearch.Text), "Id");

    private void RefreshLoans()
    {
        UI.Bind(dgvLoans, service.GetLoans(chkActive.Checked), "Id", "BookId", "MemberId");

        int memberId = (cboMember.SelectedItem as Member)?.Id ?? 0;   // keep the chosen member
        var members = service.GetMembers();
        cboMember.DataSource = members;
        var keep = members.FirstOrDefault(m => m.Id == memberId);
        if (keep != null) cboMember.SelectedItem = keep;

        cboBook.DataSource = service.GetAvailableBooks();             // only books with copies left
    }

    private void Status(string msg) => lblStatus.Text = msg;

    // ================= Books =================
    private void AddBook()
    {
        using var form = new BookForm(service);
        if (form.ShowDialog(this) == DialogResult.OK) { RefreshAll(); Status("Book added."); }
    }

    private void EditBook()
    {
        if (UI.Selected<Book>(dgvBooks) is not Book b) { UI.Warn("Select a book first."); return; }
        using var form = new BookForm(service, b);
        if (form.ShowDialog(this) == DialogResult.OK) { RefreshAll(); Status("Book updated."); }
    }

    private void DeleteBook()
    {
        if (UI.Selected<Book>(dgvBooks) is not Book b) { UI.Warn("Select a book first."); return; }
        if (MessageBox.Show($"Delete \"{b.Title}\"?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        try { service.DeleteBook(b.Id); RefreshAll(); Status("Book deleted."); }
        catch (BusinessException ex) { UI.Warn(ex.Message); }
        catch (Exception ex) { UI.Error(ex); }
    }

    // ================= Members =================
    private void AddMember()
    {
        using var form = new MemberForm(service);
        if (form.ShowDialog(this) == DialogResult.OK) { RefreshAll(); Status("Member added."); }
    }

    private void EditMember()
    {
        if (UI.Selected<Member>(dgvMembers) is not Member m) { UI.Warn("Select a member first."); return; }
        using var form = new MemberForm(service, m);
        if (form.ShowDialog(this) == DialogResult.OK) { RefreshAll(); Status("Member updated."); }
    }

    private void DeleteMember()
    {
        if (UI.Selected<Member>(dgvMembers) is not Member m) { UI.Warn("Select a member first."); return; }
        if (MessageBox.Show($"Delete {m.FullName}?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        try { service.DeleteMember(m.Id); RefreshAll(); Status("Member deleted."); }
        catch (BusinessException ex) { UI.Warn(ex.Message); }
        catch (Exception ex) { UI.Error(ex); }
    }

    // ================= Loans =================
    private void Borrow()
    {
        if (cboMember.SelectedItem is not Member m || cboBook.SelectedItem is not Book b)
        { UI.Warn("Choose a member and a book first."); return; }
        try
        {
            service.BorrowBook(b.Id, m.Id);
            RefreshAll();
            Status($"\"{b.Title}\" borrowed by {m.FullName}. Due in {LibraryService.LoanDays} days.");
        }
        catch (BusinessException ex) { UI.Warn(ex.Message); }
        catch (Exception ex) { UI.Error(ex); }
    }

    private void ReturnBook()
    {
        if (UI.Selected<Loan>(dgvLoans) is not Loan loan) { UI.Warn("Select a loan first."); return; }
        try
        {
            decimal fine = service.ReturnBook(loan.Id);
            RefreshAll();
            Status($"\"{loan.BookTitle}\" returned.");
            MessageBox.Show(fine > 0 ? $"Returned late. Fine: PHP {fine:N2}" : "Returned on time. No fine.",
                "Return", MessageBoxButtons.OK, fine > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
        }
        catch (BusinessException ex) { UI.Warn(ex.Message); }
        catch (Exception ex) { UI.Error(ex); }
    }

    // Overdue = red, returned = gray
    private void dgvLoans_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.CellStyle == null) return;
        if (dgvLoans.Rows[e.RowIndex].DataBoundItem is not Loan l) return;
        if (l.Status == "Overdue") e.CellStyle.ForeColor = Color.Firebrick;
        else if (l.Status == "Returned") e.CellStyle.ForeColor = Color.Gray;
    }
}
