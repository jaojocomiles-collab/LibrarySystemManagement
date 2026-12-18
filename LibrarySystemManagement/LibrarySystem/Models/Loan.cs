using System.ComponentModel;

namespace LibrarySystem.Models;

public class Loan
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public int MemberId { get; set; }
    [DisplayName("Book")] public string BookTitle { get; set; } = "";
    [DisplayName("Member")] public string MemberName { get; set; } = "";
    [DisplayName("Borrowed")] public DateTime BorrowedOn { get; set; }
    [DisplayName("Due")] public DateTime DueOn { get; set; }
    [DisplayName("Returned")] public DateTime? ReturnedOn { get; set; }
    [DisplayName("Fine (PHP)")] public decimal Fine { get; set; }

    // Computed property, same idea as Student.Remarks
    public string Status => ReturnedOn != null ? "Returned"
                          : DueOn.Date < DateTime.Today ? "Overdue" : "Borrowed";
}
