using LibrarySystem.Services;

namespace LibrarySystem;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            string? firstPassword = SetupService.Initialize();   // creates LibraryDB + tables on first run
            if (firstPassword != null)
                MessageBox.Show(
                    "First run: an administrator account was created.\n\n" +
                    $"Username:  admin\nPassword:  {firstPassword}\n\n" +
                    "Write it down now (Ctrl+C copies this text). You will be asked to choose a new password at login.",
                    "Administrator Account", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (BusinessException ex)
        {
            MessageBox.Show(ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Unexpected start-up error:\n" + ex.Message, "Fatal Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        var auth = new AuthService();

        // Login -> main window -> (Log Out returns here) -> login again
        while (true)
        {
            using (var login = new LoginForm(auth))
                if (login.ShowDialog() != DialogResult.OK) break;

            var main = new MainForm();
            Application.Run(main);
            if (!main.WasLoggedOut()) break;
        }
    }
}
