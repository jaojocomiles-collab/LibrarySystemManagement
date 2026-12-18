using System.ComponentModel;

namespace LibrarySystem.Models;

public class Member
{
    public int Id { get; set; }
    [DisplayName("Full Name")] public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    [DisplayName("Joined")] public DateTime JoinedOn { get; set; } = DateTime.Today;

    public override string ToString() => FullName;
}
