using System.Net.Mail;
using LibrarySystem.Data;
using LibrarySystem.Models;

namespace LibrarySystem.Services;

/// <summary>Thrown when a business rule is broken. The message is safe to show the user.</summary>
public class BusinessException : Exception
{
    public BusinessException(string message) : base(message) { }
}

/// <summary>All business rules live here. Forms call this class, never the database directly.</summary>
public class LibraryService
{
    public const int MaxLoansPerMember = 3;
    public const int LoanDays = 7;
    public const decimal FinePerDay = 5m;   // PHP per overdue day

    private readonly BookRepository books = new();
    private readonly MemberRepository members = new();
    private readonly LoanRepository loans = new();

    // ---------- Books ----------
    public List<Book> GetBooks(string keyword = "") => books.Search(keyword.Trim());
    public List<Book> GetAvailableBooks() => books.GetAvailable();

    public void SaveBook(Book b)
    {
        Session.RequireLogin();
        b.Isbn = b.Isbn.Trim(); b.Title = b.Title.Trim();
        b.Author = b.Author.Trim(); b.Category = b.Category.Trim();

        if (b.Isbn == "" || b.Title == "" || b.Author == "")
            throw new BusinessException("ISBN, title and author are required.");
        if (b.Isbn.Length > 20 || b.Title.Length > 150 || b.Author.Length > 100 || b.Category.Length > 50)
            throw new BusinessException("A field is too long (max: ISBN 20, title 150, author 100, category 50 characters).");
        if (b.Copies < 1)
            throw new BusinessException("A book needs at least 1 copy.");
        if (books.IsbnExists(b.Isbn, b.Id))
            throw new BusinessException($"A book with ISBN {b.Isbn} already exists.");

        if (b.Id == 0) { books.Add(b); return; }

        Book old = books.GetById(b.Id) ?? throw new BusinessException("This book no longer exists.");
        int onLoan = old.Copies - old.Available;
        if (b.Copies < onLoan)
            throw new BusinessException($"{onLoan} copy(ies) are currently borrowed, so total copies cannot be below {onLoan}.");
        books.Update(b);
    }

    public void DeleteBook(int id)
    {
        Session.RequireAdmin();
        if (books.HasLoans(id))
            throw new BusinessException("This book has loan records and cannot be deleted.");
        books.Delete(id);
    }

    // ---------- Members ----------
    public List<Member> GetMembers(string keyword = "") => members.Search(keyword.Trim());

    public void SaveMember(Member m)
    {
        Session.RequireLogin();
        m.FullName = m.FullName.Trim(); m.Email = m.Email.Trim().ToLower(); m.Phone = m.Phone.Trim();

        if (m.FullName == "") throw new BusinessException("Member name is required.");
        if (m.FullName.Length > 100 || m.Email.Length > 100 || m.Phone.Length > 20)
            throw new BusinessException("A field is too long (max: name 100, email 100, phone 20 characters).");
        if (!MailAddress.TryCreate(m.Email, out _) || !m.Email.Contains('.'))
            throw new BusinessException("Enter a valid email address.");
        if (members.EmailExists(m.Email, m.Id))
            throw new BusinessException("Another member already uses that email.");

        if (m.Id == 0) { m.JoinedOn = DateTime.Today; members.Add(m); }
        else members.Update(m);
    }

    public void DeleteMember(int id)
    {
        Session.RequireAdmin();
        if (members.HasLoans(id))
            throw new BusinessException("This member has loan records and cannot be deleted.");
        members.Delete(id);
    }

    // ---------- Loans ----------
    public List<Loan> GetLoans(bool activeOnly) => loans.GetAll(activeOnly);

    public void BorrowBook(int bookId, int memberId)
    {
        Session.RequireLogin();
        Book book = books.GetById(bookId) ?? throw new BusinessException("Book not found.");
        Member member = members.GetById(memberId) ?? throw new BusinessException("Member not found.");

        if (book.Available <= 0)
            throw new BusinessException($"No copies of \"{book.Title}\" are available.");

        List<Loan> active = loans.GetActiveByMember(memberId);
        if (active.Count >= MaxLoansPerMember)
            throw new BusinessException($"{member.FullName} already has {MaxLoansPerMember} books borrowed (the limit).");
        if (active.Any(l => l.BookId == bookId))
            throw new BusinessException($"{member.FullName} is already borrowing this book.");
        if (active.Any(l => l.DueOn.Date < DateTime.Today))
            throw new BusinessException($"{member.FullName} has an overdue book. Return it first.");

        loans.Borrow(bookId, memberId, DateTime.Today, DateTime.Today.AddDays(LoanDays));
    }

    /// <summary>Returns the fine charged (0 if on time).</summary>
    public decimal ReturnBook(int loanId)
    {
        Session.RequireLogin();
        Loan loan = loans.GetById(loanId) ?? throw new BusinessException("Loan not found.");
        if (loan.ReturnedOn != null) throw new BusinessException("This book was already returned.");

        int daysLate = Math.Max(0, (DateTime.Today - loan.DueOn.Date).Days);
        decimal fine = daysLate * FinePerDay;
        loans.Return(loanId, loan.BookId, DateTime.Today, fine);
        return fine;
    }
}
