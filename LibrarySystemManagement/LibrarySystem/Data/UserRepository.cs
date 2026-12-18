using LibrarySystem.Models;
using Microsoft.Data.SqlClient;

namespace LibrarySystem.Data;

public class UserRepository
{
    private const string Cols = "Id, Username, FullName, [Role], PasswordHash, IsActive, MustChange";

    private static User Map(SqlDataReader r) => new()
    {
        Id = r.GetInt32(0), Username = r.GetString(1), FullName = r.GetString(2), Role = r.GetString(3),
        PasswordHash = r.GetString(4), IsActive = r.GetBoolean(5), MustChangePassword = r.GetBoolean(6)
    };

    public List<User> GetAll() => Database.Query($"SELECT {Cols} FROM dbo.Users ORDER BY Username", Map);
    public User? GetById(int id) => Database.Query($"SELECT {Cols} FROM dbo.Users WHERE Id = @id", Map, ("@id", id)).FirstOrDefault();
    public User? GetByUsername(string name) => Database.Query($"SELECT {Cols} FROM dbo.Users WHERE Username = @u", Map, ("@u", name)).FirstOrDefault();

    public bool UsernameExists(string name) => Convert.ToInt64(Database.Scalar(
        "SELECT COUNT(*) FROM dbo.Users WHERE Username = @u", ("@u", name))) > 0;
    public long Count() => Convert.ToInt64(Database.Scalar("SELECT COUNT(*) FROM dbo.Users"));
    public long CountActiveAdmins() => Convert.ToInt64(Database.Scalar(
        "SELECT COUNT(*) FROM dbo.Users WHERE [Role] = N'Admin' AND IsActive = 1"));

    public void Add(User u) => u.Id = Convert.ToInt32(Database.Scalar(
        "INSERT INTO dbo.Users (Username, FullName, [Role], PasswordHash, IsActive, MustChange) " +
        "OUTPUT INSERTED.Id VALUES (@u, @n, @r, @h, @a, @m)",
        ("@u", u.Username), ("@n", u.FullName), ("@r", u.Role), ("@h", u.PasswordHash),
        ("@a", u.IsActive), ("@m", u.MustChangePassword)));

    public void Update(User u) => Database.Execute(
        "UPDATE dbo.Users SET FullName = @n, [Role] = @r, IsActive = @a WHERE Id = @id",
        ("@n", u.FullName), ("@r", u.Role), ("@a", u.IsActive), ("@id", u.Id));

    public void SetPassword(int id, string hash, bool mustChange) => Database.Execute(
        "UPDATE dbo.Users SET PasswordHash = @h, MustChange = @m WHERE Id = @id",
        ("@h", hash), ("@m", mustChange), ("@id", id));

    public void Delete(int id) => Database.Execute("DELETE FROM dbo.Users WHERE Id = @id", ("@id", id));
}
