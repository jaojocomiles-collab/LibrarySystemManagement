using System.Security.Cryptography;
using System.Text.RegularExpressions;
using LibrarySystem.Data;
using LibrarySystem.Models;

namespace LibrarySystem.Services;

/// <summary>Login, password hashing and user-account rules.</summary>
public class AuthService
{
    private const int Iterations = 100_000;
    private readonly UserRepository users = new();

    // ---------- Passwords are never stored. Only "iterations.salt.hash" (PBKDF2-SHA256) ----------
    public static string HashPassword(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
        return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    private static bool Verify(string password, string stored)
    {
        string[] parts = stored.Split('.');
        if (parts.Length != 3) return false;
        byte[] salt = Convert.FromBase64String(parts[1]);
        byte[] expected = Convert.FromBase64String(parts[2]);
        byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, int.Parse(parts[0]), HashAlgorithmName.SHA256, expected.Length);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }

    private static string TempPassword()
    {
        const string alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789";
        var chars = new char[10];
        for (int i = 0; i < chars.Length; i++) chars[i] = alphabet[RandomNumberGenerator.GetInt32(alphabet.Length)];
        chars[0] = "ABCDEFGHJKLMNPQRSTUVWXYZ"[RandomNumberGenerator.GetInt32(24)];   // guarantees a letter
        chars[^1] = (char)('2' + RandomNumberGenerator.GetInt32(8));                  // guarantees a digit
        return new string(chars);
    }

    private static void CheckPassword(string pw)
    {
        if (pw.Length < 8 || !pw.Any(char.IsLetter) || !pw.Any(char.IsDigit))
            throw new BusinessException("Password must be at least 8 characters and contain letters and numbers.");
    }

    /// <summary>First run only: creates the "admin" account with a random one-time password. Returns it, or null.</summary>
    public string? EnsureDefaultAdmin()
    {
        if (users.Count() > 0) return null;
        string temp = TempPassword();
        users.Add(new User
        {
            Username = "admin", FullName = "Administrator", Role = Roles.Admin,
            PasswordHash = HashPassword(temp), MustChangePassword = true
        });
        return temp;
    }

    // ---------- Login ----------
    public User Login(string username, string password)
    {
        User? u = users.GetByUsername(username.Trim());
        // Same message for "no such user" and "wrong password" so attackers learn nothing
        if (u == null || !Verify(password, u.PasswordHash))
            throw new BusinessException("Invalid username or password.");
        if (!u.IsActive)
            throw new BusinessException("This account is disabled. Contact an administrator.");
        Session.Start(u);
        return u;
    }

    public void ChangePassword(string current, string newPassword)
    {
        Session.RequireLogin();
        User u = users.GetById(Session.Current!.Id) ?? throw new BusinessException("Account not found.");
        if (!Verify(current, u.PasswordHash)) throw new BusinessException("Current password is incorrect.");
        CheckPassword(newPassword);
        if (Verify(newPassword, u.PasswordHash)) throw new BusinessException("The new password must be different.");
        users.SetPassword(u.Id, HashPassword(newPassword), false);
        Session.Current.MustChangePassword = false;
    }

    // ---------- User management (admin only) ----------
    public List<User> GetUsers() { Session.RequireAdmin(); return users.GetAll(); }

    public void CreateUser(User u, string password)
    {
        Session.RequireAdmin();
        u.Username = u.Username.Trim(); u.FullName = u.FullName.Trim();
        if (!Regex.IsMatch(u.Username, "^[A-Za-z0-9_]{3,20}$"))
            throw new BusinessException("Username must be 3-20 letters, numbers or underscores.");
        if (u.FullName == "") throw new BusinessException("Full name is required.");
        if (u.Role != Roles.Admin && u.Role != Roles.Librarian) throw new BusinessException("Choose a role.");
        CheckPassword(password);
        if (users.UsernameExists(u.Username)) throw new BusinessException("That username is already taken.");

        u.PasswordHash = HashPassword(password);
        u.MustChangePassword = true;     // the person picks their own password at first login
        u.IsActive = true;
        users.Add(u);
    }

    public void UpdateUser(User u)
    {
        Session.RequireAdmin();
        u.FullName = u.FullName.Trim();
        if (u.FullName == "") throw new BusinessException("Full name is required.");
        User old = users.GetById(u.Id) ?? throw new BusinessException("User not found.");

        if (u.Id == Session.Current!.Id && (u.Role != old.Role || !u.IsActive))
            throw new BusinessException("You cannot change your own role or disable your own account.");
        if (old.Role == Roles.Admin && old.IsActive && (u.Role != Roles.Admin || !u.IsActive) && users.CountActiveAdmins() <= 1)
            throw new BusinessException("There must be at least one active administrator.");
        users.Update(u);
    }

    public void SetActive(int id, bool active)
    {
        Session.RequireAdmin();
        User u = users.GetById(id) ?? throw new BusinessException("User not found.");
        u.IsActive = active;
        UpdateUser(u);
    }

    /// <summary>Gives the user a random temporary password. Returns it so the admin can pass it on.</summary>
    public string ResetPassword(int id)
    {
        Session.RequireAdmin();
        User u = users.GetById(id) ?? throw new BusinessException("User not found.");
        string temp = TempPassword();
        users.SetPassword(u.Id, HashPassword(temp), true);
        return temp;
    }

    public void DeleteUser(int id)
    {
        Session.RequireAdmin();
        User u = users.GetById(id) ?? throw new BusinessException("User not found.");
        if (u.Id == Session.Current!.Id) throw new BusinessException("You cannot delete your own account.");
        if (u.Role == Roles.Admin && u.IsActive && users.CountActiveAdmins() <= 1)
            throw new BusinessException("There must be at least one active administrator.");
        users.Delete(id);
    }
}
