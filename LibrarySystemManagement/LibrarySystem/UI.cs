namespace LibrarySystem;

/// <summary>Small helpers so the forms stay short.</summary>
public static class UI
{
    public static DataGridView Grid() => new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false,
        BackgroundColor = SystemColors.Window
    };

    public static void Bind(DataGridView g, object data, params string[] hide)
    {
        g.DataSource = data;
        foreach (DataGridViewColumn c in g.Columns)
        {
            if (hide.Contains(c.Name)) c.Visible = false;
            else if (c.ValueType == typeof(DateTime) || c.ValueType == typeof(DateTime?))
                c.DefaultCellStyle.Format = "MMM dd, yyyy";
            else if (c.ValueType == typeof(decimal)) c.DefaultCellStyle.Format = "N2";
        }
    }

    public static T? Selected<T>(DataGridView g) where T : class => g.CurrentRow?.DataBoundItem as T;

    public static Label Lbl(string text) => new() { Text = text, AutoSize = true, Margin = new Padding(6, 8, 3, 0) };

    public static Button Btn(string text, EventHandler onClick, bool secondary = false)
    {
        var b = new Button { Text = text, AutoSize = true, Tag = secondary ? "secondary" : null };
        b.Click += onClick;
        return b;
    }

    public static FlowLayoutPanel Bar(params Control[] items)
    {
        var p = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 52, Padding = new Padding(0, 6, 0, 0), WrapContents = false };
        p.Controls.AddRange(items);
        return p;
    }

    // ----- dialog layout: label + field rows -----
    public static TableLayoutPanel Table()
    {
        var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(12) };
        t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
        t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        return t;
    }

    public static void Row(TableLayoutPanel t, string label, Control field)
    {
        field.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        field.Margin = new Padding(3, 6, 3, 6);
        t.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left });
        t.Controls.Add(field);
    }

    public static void Buttons(TableLayoutPanel t, Button save, Button cancel)
    {
        var f = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill, AutoSize = true };
        f.Controls.Add(cancel);   // first added = right-most
        f.Controls.Add(save);
        t.Controls.Add(f);
        t.SetColumnSpan(f, 2);
    }

    public static void Warn(string msg) =>
        MessageBox.Show(msg, "Library System", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static void Error(Exception ex) =>
        MessageBox.Show("Unexpected error:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
