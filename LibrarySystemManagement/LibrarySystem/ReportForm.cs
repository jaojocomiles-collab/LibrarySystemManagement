using System.Data;
using System.Globalization;
using System.Text;
using LibrarySystem.Services;

namespace LibrarySystem;

public class ReportForm : Form
{
    private readonly ReportService reports;
    private readonly ComboBox cboReport = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 190 };
    private readonly DateTimePicker dtpFrom = new() { Format = DateTimePickerFormat.Short, Width = 105, Value = DateTime.Today.AddDays(-30) };
    private readonly DateTimePicker dtpTo = new() { Format = DateTimePickerFormat.Short, Width = 105, Value = DateTime.Today };
    private readonly DataGridView dgv = UI.Grid();
    private readonly Label lblTotals = new() { Dock = DockStyle.Bottom, Height = 30, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(8, 0, 0, 0), Font = new Font(SystemFonts.DefaultFont, FontStyle.Bold) };
    private DataTable? current;

    public ReportForm(ReportService reports)
    {
        this.reports = reports;
        Text = "Reports";
        ClientSize = new Size(900, 480);
        MinimumSize = new Size(760, 360);
        StartPosition = FormStartPosition.CenterParent;
        Padding = new Padding(16, 10, 16, 10);

        cboReport.Items.AddRange(ReportService.Names);
        cboReport.SelectedIndexChanged += (s, e) =>
        {
            bool dates = ReportService.UsesDates((string)cboReport.SelectedItem!);
            dtpFrom.Enabled = dtpTo.Enabled = dates;      // only some reports use the date range
            RunReport();
        };

        Controls.Add(dgv);
        Controls.Add(lblTotals);
        Controls.Add(UI.Bar(UI.Lbl("Report:"), cboReport, UI.Lbl("From:"), dtpFrom, UI.Lbl("To:"), dtpTo,
            UI.Btn("Run", (s, e) => RunReport()), UI.Btn("Export CSV...", (s, e) => ExportCsv(), true)));
        Theme.Apply(this);
        lblTotals.Font = new Font(Font, FontStyle.Bold);
        Load += (s, e) => cboReport.SelectedIndex = 0;
    }

    private void RunReport()
    {
        if (cboReport.SelectedItem is not string name) return;
        try
        {
            current = reports.Run(name, dtpFrom.Value, dtpTo.Value);
            dgv.DataSource = current;

            var parts = new List<string> { $"{current.Rows.Count} row(s)" };
            foreach (DataColumn c in current.Columns)
                if (c.ColumnName.EndsWith("(PHP)"))
                {
                    decimal sum = current.Rows.Cast<DataRow>().Sum(r => Convert.ToDecimal(r[c]));
                    parts.Add($"Total {c.ColumnName}: {sum:N2}");
                }
            lblTotals.Text = string.Join("     ", parts);
        }
        catch (BusinessException ex) { UI.Warn(ex.Message); }
        catch (Exception ex) { UI.Error(ex); }
    }

    private void ExportCsv()
    {
        if (current == null || cboReport.SelectedItem is not string name) return;
        using var dialog = new SaveFileDialog
        {
            Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
            FileName = $"{name.Replace(' ', '_')}_{DateTime.Today:yyyyMMdd}.csv"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            var sb = new StringBuilder();
            sb.AppendLine(string.Join(",", current.Columns.Cast<DataColumn>().Select(c => Csv(c.ColumnName))));
            foreach (DataRow row in current.Rows)
                sb.AppendLine(string.Join(",", row.ItemArray.Select(v => Csv(Convert.ToString(v, CultureInfo.InvariantCulture)))));
            File.WriteAllText(dialog.FileName, sb.ToString(), new UTF8Encoding(true));   // BOM so Excel reads it correctly
            MessageBox.Show($"Saved {current.Rows.Count} row(s) to {Path.GetFileName(dialog.FileName)}.", "Export",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Could not save the file.\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Quotes fields with commas/quotes/newlines; defuses text that Excel would run as a formula
    private static string Csv(string? s)
    {
        s ??= "";
        if (s.Length > 0 && (s[0] == '=' || s[0] == '+' || s[0] == '@')) s = "'" + s;
        return s.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0 ? "\"" + s.Replace("\"", "\"\"") + "\"" : s;
    }
}
