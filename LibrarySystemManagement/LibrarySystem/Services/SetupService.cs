using LibrarySystem.Data;
using Microsoft.Data.SqlClient;

namespace LibrarySystem.Services;

/// <summary>Start-up work, so the forms/Program never touch the data layer directly.</summary>
public static class SetupService
{
    /// <summary>
    /// Creates the database and tables if needed, and the first admin account.
    /// Returns the admin's one-time password on the very first run, otherwise null.
    /// </summary>
    public static string? Initialize()
    {
        try
        {
            Database.Initialize();
            return new AuthService().EnsureDefaultAdmin();
        }
        catch (SqlException ex)
        {
            throw new BusinessException(
                $"Could not connect to or set up SQL Server \"{Database.ServerName}\".\n\n{ex.Message}\n\n" +
                "Check that SQL Server is running and that ServerName in Data\\Database.cs is correct.");
        }
    }
}
