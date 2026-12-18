using System.ComponentModel;

namespace LibrarySystem.Models;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Librarian = "Librarian";
}

public class User
{
    [Browsable(false)] public int Id { get; set; }
    public string Username { get; set; } = "";
    [DisplayName("Full Name")] public string FullName { get; set; } = "";
    public string Role { get; set; } = Roles.Librarian;
    [DisplayName("Active")] public bool IsActive { get; set; } = true;
    [Browsable(false)] public string PasswordHash { get; set; } = "";
    [Browsable(false)] public bool MustChangePassword { get; set; }
}
