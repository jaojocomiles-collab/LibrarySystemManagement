using System.Data;
using LibrarySystem.Data;

namespace LibrarySystem.Services;

public class ReportService
{
    public static readonly string[] Names =
        { "Summary", "Overdue Loans", "Loan History", "Most Borrowed Books", "Member Activity", "Fines Collected" };

    /// <summary>Reports that respect the From/To date pickers.</summary>
    public static bool UsesDates(string name) =>
        name is "Loan History" or "Most Borrowed Books" or "Member Activity" or "Fines Collected";

    private readonly ReportRepository repo = new();

    public DataTable Run(string name, DateTime from, DateTime to)
    {
        Session.RequireLogin();
        if (UsesDates(name) && from.Date > to.Date)
            throw new BusinessException("The From date must not be after the To date.");

        DateTime f = from.Date, t = to.Date;
        return name switch
        {
            "Summary" => repo.Summary(),
            "Overdue Loans" => repo.Overdue(LibraryService.FinePerDay),
            "Loan History" => repo.History(f, t),
            "Most Borrowed Books" => repo.MostBorrowed(f, t),
            "Member Activity" => repo.MemberActivity(f, t),
            "Fines Collected" => repo.Fines(f, t),
            _ => throw new BusinessException("Unknown report.")
        };
    }
}
