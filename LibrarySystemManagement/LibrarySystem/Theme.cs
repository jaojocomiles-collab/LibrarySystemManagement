namespace LibrarySystem;

/// <summary>
/// One place for the look of the whole app. Change the colors below and every screen follows.
/// Call Theme.Apply(this) at the end of a form's constructor.
/// </summary>
public static class Theme
{
    // ----- Palette: light green + moss green -----
    public static readonly Color Moss      = ColorTranslator.FromHtml("#5B7042");   // primary: buttons, headers, sidebar
    public static readonly Color MossDark  = ColorTranslator.FromHtml("#44562F");   // pressed / active
    public static readonly Color MossHover = ColorTranslator.FromHtml("#6D8651");   // hover
    public static readonly Color Light     = ColorTranslator.FromHtml("#EEF4E4");   // window background
    public static readonly Color LightMid  = ColorTranslator.FromHtml("#D8E6C3");   // selection, borders
    public static readonly Color Surface   = ColorTranslator.FromHtml("#FAFCF6");   // inputs, rows, menus
    public static readonly Color Stripe    = ColorTranslator.FromHtml("#F2F7E9");   // alternate grid rows
    public static readonly Color Ink       = ColorTranslator.FromHtml("#2F3B22");   // text

    public static readonly Font BaseFont = new("Segoe UI", 10f);

    public static void Apply(Form form)
    {
        form.BackColor = Light;
        form.Font = BaseFont;
        foreach (Control c in form.Controls) Style(c);
    }

    private static void Style(Control c)
    {
        if (c.Tag as string == "nostyle") return;       // a panel that styles itself (the sidebar)

        switch (c)
        {
            case Button b: StyleButton(b); break;
            case DataGridView g: StyleGrid(g); break;
            case TextBox t: t.BorderStyle = BorderStyle.FixedSingle; t.BackColor = Surface; t.ForeColor = Ink; break;
            case ComboBox cb: cb.FlatStyle = FlatStyle.Flat; cb.BackColor = Surface; cb.ForeColor = Ink; break;
            case NumericUpDown n: n.BorderStyle = BorderStyle.FixedSingle; n.BackColor = Surface; n.ForeColor = Ink; break;
            case DateTimePicker d:
                d.CalendarTitleBackColor = Moss; d.CalendarTitleForeColor = Color.White;
                d.CalendarMonthBackground = Surface; d.CalendarForeColor = Ink; break;
            case MenuStrip or StatusStrip: StyleStrip((ToolStrip)c); break;
            case Label l: l.ForeColor = Ink; break;
            case CheckBox or RadioButton: c.ForeColor = Ink; break;
        }

        if (c is NumericUpDown or ComboBox or DateTimePicker) return;   // they contain inner controls
        if (c is FlowLayoutPanel flow) AlignBarItems(flow);
        foreach (Control child in c.Controls) Style(child);
    }

    private static void StyleButton(Button b)
    {
        if (b.Tag as string == "nav") return;
        bool secondary = b.Tag as string == "secondary" || b.DialogResult == DialogResult.Cancel;

        b.FlatStyle = FlatStyle.Flat;
        b.UseVisualStyleBackColor = false;
        b.Cursor = Cursors.Hand;
        b.AutoSize = true;
        b.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        b.MinimumSize = new Size(84, 34);
        b.Padding = new Padding(12, 2, 12, 2);

        if (secondary)   // outlined button: Cancel, Delete, Export
        {
            b.BackColor = Surface; b.ForeColor = MossDark;
            b.FlatAppearance.BorderSize = 1; b.FlatAppearance.BorderColor = Moss;
            b.FlatAppearance.MouseOverBackColor = LightMid; b.FlatAppearance.MouseDownBackColor = LightMid;
        }
        else             // solid moss button
        {
            b.BackColor = Moss; b.ForeColor = Color.White;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = MossHover; b.FlatAppearance.MouseDownBackColor = MossDark;
        }
    }

    private static void StyleGrid(DataGridView g)
    {
        g.BorderStyle = BorderStyle.None;
        g.BackgroundColor = Light;
        g.GridColor = LightMid;
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        g.EnableHeadersVisualStyles = false;

        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.ColumnHeadersHeight = 38;
        var head = g.ColumnHeadersDefaultCellStyle;
        head.BackColor = Moss; head.ForeColor = Color.White;
        head.SelectionBackColor = Moss; head.SelectionForeColor = Color.White;
        head.Font = new Font(BaseFont, FontStyle.Bold);
        head.Alignment = DataGridViewContentAlignment.MiddleLeft;
        head.Padding = new Padding(8, 0, 8, 0);

        g.RowTemplate.Height = 32;
        g.DefaultCellStyle.BackColor = Surface; g.DefaultCellStyle.ForeColor = Ink;
        g.DefaultCellStyle.SelectionBackColor = LightMid; g.DefaultCellStyle.SelectionForeColor = Ink;
        g.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
        g.AlternatingRowsDefaultCellStyle.BackColor = Stripe;
    }

    private static void StyleStrip(ToolStrip s)
    {
        s.Renderer = new ToolStripProfessionalRenderer(new MossColors()) { RoundedEdges = false };
        s.BackColor = Light; s.ForeColor = Ink; s.Font = BaseFont;
        foreach (ToolStripItem item in s.Items) StyleItem(item);
    }

    private static void StyleItem(ToolStripItem item)
    {
        item.ForeColor = Ink;
        if (item is ToolStripMenuItem m)
            foreach (ToolStripItem sub in m.DropDownItems) StyleItem(sub);
    }

    // Lines up labels, inputs and buttons that sit side by side in a toolbar row
    private static void AlignBarItems(FlowLayoutPanel flow)
    {
        foreach (Control c in flow.Controls)
            c.Margin = c switch
            {
                Button => new Padding(3, 3, 3, 3),
                Label => new Padding(10, 10, 3, 0),
                CheckBox => new Padding(14, 9, 3, 0),
                _ => new Padding(3, 5, 3, 0)
            };
    }

    // Menu colors (the default menu is gray/blue)
    private sealed class MossColors : ProfessionalColorTable
    {
        public MossColors() { UseSystemColors = false; }
        public override Color MenuItemSelected => LightMid;
        public override Color MenuItemBorder => LightMid;
        public override Color MenuItemSelectedGradientBegin => LightMid;
        public override Color MenuItemSelectedGradientEnd => LightMid;
        public override Color MenuItemPressedGradientBegin => LightMid;
        public override Color MenuItemPressedGradientMiddle => LightMid;
        public override Color MenuItemPressedGradientEnd => LightMid;
        public override Color MenuBorder => LightMid;
        public override Color ToolStripDropDownBackground => Surface;
        public override Color ImageMarginGradientBegin => Surface;
        public override Color ImageMarginGradientMiddle => Surface;
        public override Color ImageMarginGradientEnd => Surface;
        public override Color SeparatorDark => LightMid;
        public override Color SeparatorLight => Surface;
        public override Color MenuStripGradientBegin => Light;
        public override Color MenuStripGradientEnd => Light;
        public override Color StatusStripGradientBegin => Light;
        public override Color StatusStripGradientEnd => Light;
        public override Color ToolStripBorder => LightMid;
    }
}
