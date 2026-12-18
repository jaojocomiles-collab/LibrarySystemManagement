using System.Data;

namespace LibrarySystem.Data;

// Each report is one SELECT. Column aliases become the grid / CSV headers.
// Dates are returned as text (yyyy-MM-dd) so the grid and the CSV show them cleanly.
public class ReportRepository
{
    private const string Today = "CAST(GETDATE() AS DATE)";
    private const string Joins = "FROM dbo.Loans l JOIN dbo.Books b ON b.Id = l.BookId JOIN dbo.Members m ON m.Id = l.MemberId";

    public DataTable Summary() => Database.QueryTable($@"
        SELECT N'Book titles' AS Item, CAST(COUNT(*) AS NVARCHAR(20)) AS Value FROM dbo.Books
        UNION ALL SELECT N'Total copies', CAST(COALESCE(SUM(Copies), 0) AS NVARCHAR(20)) FROM dbo.Books
        UNION ALL SELECT N'Copies available', CAST(COALESCE(SUM(Available), 0) AS NVARCHAR(20)) FROM dbo.Books
        UNION ALL SELECT N'Members', CAST(COUNT(*) AS NVARCHAR(20)) FROM dbo.Members
        UNION ALL SELECT N'Books currently borrowed', CAST(COUNT(*) AS NVARCHAR(20)) FROM dbo.Loans WHERE ReturnedOn IS NULL
        UNION ALL SELECT N'Overdue loans', CAST(COUNT(*) AS NVARCHAR(20)) FROM dbo.Loans WHERE ReturnedOn IS NULL AND DueOn < {Today}
        UNION ALL SELECT N'Fines collected (PHP)', CAST(COALESCE(SUM(Fine), 0) AS NVARCHAR(20)) FROM dbo.Loans");

    public DataTable Overdue(decimal finePerDay) => Database.QueryTable($@"
        SELECT m.FullName AS Member, m.Phone AS Phone, b.Title AS Book,
               CONVERT(VARCHAR(10), l.DueOn, 23) AS [Due Date],
               DATEDIFF(DAY, l.DueOn, {Today}) AS [Days Overdue],
               DATEDIFF(DAY, l.DueOn, {Today}) * @fine AS [Fine So Far (PHP)]
        {Joins} WHERE l.ReturnedOn IS NULL AND l.DueOn < {Today} ORDER BY l.DueOn",
        ("@fine", finePerDay));

    public DataTable History(DateTime from, DateTime to) => Database.QueryTable($@"
        SELECT CONVERT(VARCHAR(10), l.BorrowedOn, 23) AS Borrowed, b.Title AS Book, m.FullName AS Member,
               CONVERT(VARCHAR(10), l.DueOn, 23) AS Due,
               COALESCE(CONVERT(VARCHAR(10), l.ReturnedOn, 23), '') AS Returned,
               l.Fine AS [Fine (PHP)]
        {Joins} WHERE l.BorrowedOn BETWEEN @f AND @t ORDER BY l.BorrowedOn DESC, l.Id DESC",
        ("@f", from.Date), ("@t", to.Date));

    public DataTable MostBorrowed(DateTime from, DateTime to) => Database.QueryTable($@"
        SELECT TOP (10) b.Title AS Book, b.Author AS Author, COUNT(*) AS [Times Borrowed]
        {Joins} WHERE l.BorrowedOn BETWEEN @f AND @t
        GROUP BY b.Id, b.Title, b.Author ORDER BY COUNT(*) DESC, b.Title",
        ("@f", from.Date), ("@t", to.Date));

    public DataTable MemberActivity(DateTime from, DateTime to) => Database.QueryTable(@"
        SELECT m.FullName AS Member, COUNT(l.Id) AS [Total Loans],
               SUM(CASE WHEN l.Id IS NOT NULL AND l.ReturnedOn IS NULL THEN 1 ELSE 0 END) AS [Still Borrowed],
               COALESCE(SUM(l.Fine), 0) AS [Fines (PHP)]
        FROM dbo.Members m LEFT JOIN dbo.Loans l ON l.MemberId = m.Id AND l.BorrowedOn BETWEEN @f AND @t
        GROUP BY m.Id, m.FullName ORDER BY COUNT(l.Id) DESC, m.FullName",
        ("@f", from.Date), ("@t", to.Date));

    public DataTable Fines(DateTime from, DateTime to) => Database.QueryTable($@"
        SELECT CONVERT(VARCHAR(10), l.ReturnedOn, 23) AS [Returned On], m.FullName AS Member, b.Title AS Book,
               l.Fine AS [Fine (PHP)]
        {Joins} WHERE l.Fine > 0 AND l.ReturnedOn BETWEEN @f AND @t ORDER BY l.ReturnedOn DESC",
        ("@f", from.Date), ("@t", to.Date));
}
