using System.Data;
using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace LibrarySystem.Data;

/// <summary>Low-level SQL Server helpers. Every query is parameterized (no SQL injection).</summary>
public static class Database
{
    // ============ CHANGE THESE TO MATCH YOUR SQL SERVER ============
    //   Visual Studio LocalDB : (localdb)\MSSQLLocalDB
    //   SQL Server Express    : .\SQLEXPRESS
    //   Default instance      : localhost        (or the name shown in SSMS "Connect to Server")
    public const string ServerName = @"(localdb)\MSSQLLocalDB";
    public const string SqlUser = "";        // leave empty to use your Windows login
    public const string SqlPassword = "";    // only used when SqlUser is filled in
    // ================================================================

    private const string DatabaseName = "LibraryDB";   // must match Schema.sql

    private static string ConnString(string database) =>
        $"Server={ServerName};Database={database};" +
        (SqlUser == "" ? "Integrated Security=True;" : $"User Id={SqlUser};Password={SqlPassword};") +
        "Encrypt=True;TrustServerCertificate=True;Connect Timeout=15";

    public static SqlConnection Open()
    {
        var conn = new SqlConnection(ConnString(DatabaseName));
        conn.Open();
        return conn;
    }

    /// <summary>Escapes % _ [ so a search box can't act as a wildcard pattern.</summary>
    public static string Like(string keyword) =>
        "%" + keyword.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";

    private static SqlCommand Cmd(SqlConnection conn, SqlTransaction? tx, string sql,
        (string Name, object? Value)[] p)
    {
        var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = sql;
        foreach (var (name, value) in p) cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return cmd;
    }

    /// <summary>Runs INSERT/UPDATE/DELETE on an existing connection (used for transactions).</summary>
    public static int Run(SqlConnection conn, SqlTransaction? tx, string sql,
        params (string Name, object? Value)[] p)
    {
        using var cmd = Cmd(conn, tx, sql, p);
        return cmd.ExecuteNonQuery();
    }

    public static int Execute(string sql, params (string Name, object? Value)[] p)
    {
        using var conn = Open();
        return Run(conn, null, sql, p);
    }

    public static object? Scalar(string sql, params (string Name, object? Value)[] p)
    {
        using var conn = Open();
        using var cmd = Cmd(conn, null, sql, p);
        return cmd.ExecuteScalar();
    }

    public static List<T> Query<T>(string sql, Func<SqlDataReader, T> map,
        params (string Name, object? Value)[] p)
    {
        using var conn = Open();
        using var cmd = Cmd(conn, null, sql, p);
        using var reader = cmd.ExecuteReader();
        var list = new List<T>();
        while (reader.Read()) list.Add(map(reader));
        return list;
    }

    /// <summary>Runs a SELECT and returns the result as a DataTable (used by reports).</summary>
    public static DataTable QueryTable(string sql, params (string Name, object? Value)[] p)
    {
        using var conn = Open();
        using var cmd = Cmd(conn, null, sql, p);
        using var reader = cmd.ExecuteReader();
        var table = new DataTable();
        table.Load(reader);
        return table;
    }

    /// <summary>Creates LibraryDB and its tables if they do not exist yet (runs Schema.sql).</summary>
    public static void Initialize()
    {
        var asm = Assembly.GetExecutingAssembly();
        string resource = asm.GetManifestResourceNames()
            .First(n => n.EndsWith("Schema.sql", StringComparison.OrdinalIgnoreCase));
        using var stream = asm.GetManifestResourceStream(resource)!;
        using var reader = new StreamReader(stream);
        string script = reader.ReadToEnd();

        using var conn = new SqlConnection(ConnString("master"));   // the script creates LibraryDB, then USEs it
        conn.Open();
        foreach (string batch in Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase))
            if (batch.Trim() != "") Run(conn, null, batch);
    }
}
