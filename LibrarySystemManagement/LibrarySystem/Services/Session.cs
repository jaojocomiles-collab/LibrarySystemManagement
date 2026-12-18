using LibrarySystem.Models;

namespace LibrarySystem.Services;

/// <summary>Who is logged in right now. The business layer checks this before sensitive actions.</summary>
public static class Session
{
    public static User? Current { get; private set; }
    public static bool IsAdmin => Current?.Role == Roles.Admin;

    public static void Start(User user) => Current = user;
    public static void End() => Current = null;

    public static void RequireLogin()
    {
        if (Current == null) throw new BusinessException("Please log in first.");
    }

    public static void RequireAdmin()
    {
        RequireLogin();
        if (!IsAdmin) throw new BusinessException("Only an administrator can do that.");
    }
}
