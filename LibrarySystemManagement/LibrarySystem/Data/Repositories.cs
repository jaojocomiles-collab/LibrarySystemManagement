using LibrarySystem.Models;
using Microsoft.Data.SqlClient;

namespace LibrarySystem.Data;

// Repositories only talk to the database. No business rules here.

public class BookRepository
{
    private const string Cols = "Id, Isbn, Title, Author, Category, Copies, Available";

    private static Book Map(SqlDataReader r) => new()
    {
        Id = r.GetInt32(0), Isbn = r.GetString(1), Title = r.GetString(2), Author = r.GetString(3),
        Category = r.GetString(4), Copies = r.GetInt32(5), Available = r.GetInt32(6)
    };

    public List<Book> Search(string keyword) => Database.Query(
        $"SELECT {Cols} FROM dbo.Books WHERE Title LIKE @k OR Author LIKE @k OR Isbn LIKE @k ORDER BY Title",
        Map, ("@k", Database.Like(keyword)));

    public List<Book> GetAvailable() => Database.Query(
        $"SELECT {Cols} FROM dbo.Books WHERE Available > 0 ORDER BY Title", Map);

    public Book? GetById(int id) => Database.Query(
        $"SELECT {Cols} FROM dbo.Books WHERE Id = @id", Map, ("@id", id)).FirstOrDefault();

    public bool IsbnExists(string isbn, int excludeId) => Convert.ToInt64(Database.Scalar(
        "SELECT COUNT(*) FROM dbo.Books WHERE Isbn = @i AND Id <> @id", ("@i", isbn), ("@id", excludeId))) > 0;

    public bool HasLoans(int id) => Convert.ToInt64(Database.Scalar(
        "SELECT COUNT(*) FROM dbo.Loans WHERE BookId = @id", ("@id", id))) > 0;

    public void Add(Book b) => b.Id = Convert.ToInt32(Database.Scalar(
        "INSERT INTO dbo.Books (Isbn, Title, Author, Category, Copies, Available) " +
        "OUTPUT INSERTED.Id VALUES (@i, @t, @a, @c, @n, @n)",
        ("@i", b.Isbn), ("@t", b.Title), ("@a", b.Author), ("@c", b.Category), ("@n", b.Copies)));

    // T-SQL evaluates every right-hand side with the OLD row values, so Copies below is the old total
    public void Update(Book b) => Database.Execute(
        "UPDATE dbo.Books SET Isbn=@i, Title=@t, Author=@a, Category=@c, " +
        "Available = Available + (@n - Copies), Copies=@n WHERE Id=@id",
        ("@i", b.Isbn), ("@t", b.Title), ("@a", b.Author), ("@c", b.Category),
        ("@n", b.Copies), ("@id", b.Id));

    public void Delete(int id) => Database.Execute("DELETE FROM dbo.Books WHERE Id = @id", ("@id", id));
}

public class MemberRepository
{
    private const string Cols = "Id, FullName, Email, Phone, JoinedOn";

    private static Member Map(SqlDataReader r) => new()
    {
        Id = r.GetInt32(0), FullName = r.GetString(1), Email = r.GetString(2),
        Phone = r.GetString(3), JoinedOn = r.GetDateTime(4)
    };

    public List<Member> Search(string keyword) => Database.Query(
        $"SELECT {Cols} FROM dbo.Members WHERE FullName LIKE @k OR Email LIKE @k ORDER BY FullName",
        Map, ("@k", Database.Like(keyword)));

    public Member? GetById(int id) => Database.Query(
        $"SELECT {Cols} FROM dbo.Members WHERE Id = @id", Map, ("@id", id)).FirstOrDefault();

    public bool EmailExists(string email, int excludeId) => Convert.ToInt64(Database.Scalar(
        "SELECT COUNT(*) FROM dbo.Members WHERE Email = @e AND Id <> @id", ("@e", email), ("@id", excludeId))) > 0;

    public bool HasLoans(int id) => Convert.ToInt64(Database.Scalar(
        "SELECT COUNT(*) FROM dbo.Loans WHERE MemberId = @id", ("@id", id))) > 0;

    public void Add(Member m) => m.Id = Convert.ToInt32(Database.Scalar(
        "INSERT INTO dbo.Members (FullName, Email, Phone, JoinedOn) OUTPUT INSERTED.Id VALUES (@n, @e, @p, @j)",
        ("@n", m.FullName), ("@e", m.Email), ("@p", m.Phone), ("@j", m.JoinedOn.Date)));

    public void Update(Member m) => Database.Execute(
        "UPDATE dbo.Members SET FullName=@n, Email=@e, Phone=@p WHERE Id=@id",
        ("@n", m.FullName), ("@e", m.Email), ("@p", m.Phone), ("@id", m.Id));

    public void Delete(int id) => Database.Execute("DELETE FROM dbo.Members WHERE Id = @id", ("@id", id));
}

public class LoanRepository
{
    private const string Select = @"
        SELECT l.Id, l.BookId, l.MemberId, b.Title, m.FullName, l.BorrowedOn, l.DueOn, l.ReturnedOn, l.Fine
        FROM dbo.Loans l JOIN dbo.Books b ON b.Id = l.BookId JOIN dbo.Members m ON m.Id = l.MemberId";

    private static Loan Map(SqlDataReader r) => new()
    {
        Id = r.GetInt32(0), BookId = r.GetInt32(1), MemberId = r.GetInt32(2),
        BookTitle = r.GetString(3), MemberName = r.GetString(4),
        BorrowedOn = r.GetDateTime(5), DueOn = r.GetDateTime(6),
        ReturnedOn = r.IsDBNull(7) ? null : r.GetDateTime(7),
        Fine = r.GetDecimal(8)
    };

    public List<Loan> GetAll(bool activeOnly) => Database.Query(
        Select + (activeOnly ? " WHERE l.ReturnedOn IS NULL" : "") + " ORDER BY l.BorrowedOn DESC, l.Id DESC", Map);

    public List<Loan> GetActiveByMember(int memberId) => Database.Query(
        Select + " WHERE l.MemberId = @m AND l.ReturnedOn IS NULL", Map, ("@m", memberId));

    public Loan? GetById(int id) => Database.Query(
        Select + " WHERE l.Id = @id", Map, ("@id", id)).FirstOrDefault();

    // Two statements that must succeed together -> one transaction (disposing without Commit rolls back)
    public void Borrow(int bookId, int memberId, DateTime borrowedOn, DateTime dueOn)
    {
        using var conn = Database.Open();
        using var tx = conn.BeginTransaction();
        int taken = Database.Run(conn, tx,
            "UPDATE dbo.Books SET Available = Available - 1 WHERE Id = @b AND Available > 0", ("@b", bookId));
        if (taken != 1) throw new InvalidOperationException("No copy available.");
        Database.Run(conn, tx,
            "INSERT INTO dbo.Loans (BookId, MemberId, BorrowedOn, DueOn, Fine) VALUES (@b, @m, @o, @d, 0)",
            ("@b", bookId), ("@m", memberId), ("@o", borrowedOn.Date), ("@d", dueOn.Date));
        tx.Commit();
    }

    public void Return(int loanId, int bookId, DateTime returnedOn, decimal fine)
    {
        using var conn = Database.Open();
        using var tx = conn.BeginTransaction();
        int closed = Database.Run(conn, tx,
            "UPDATE dbo.Loans SET ReturnedOn = @r, Fine = @f WHERE Id = @id AND ReturnedOn IS NULL",
            ("@r", returnedOn.Date), ("@f", fine), ("@id", loanId));
        if (closed != 1) throw new InvalidOperationException("This loan was already returned.");
        Database.Run(conn, tx, "UPDATE dbo.Books SET Available = Available + 1 WHERE Id = @b", ("@b", bookId));
        tx.Commit();
    }
}
