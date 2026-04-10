using System.Windows;
using WpfGradesCenter.Data;
using WpfGradesCenter.Views;

namespace WpfGradesCenter
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var (repo, sampleEmails) = DataSeeder.CreateRepository();
            UserSession.Initialize(repo, repo);

#if DEBUG
            System.Diagnostics.Debug.WriteLine("=== Sample logins ===");
            System.Diagnostics.Debug.WriteLine("Teachers  (password: tpass)");
            System.Diagnostics.Debug.WriteLine("  dan.popa@uni.ro");
            System.Diagnostics.Debug.WriteLine("  maria.stanescu@uni.ro");
            System.Diagnostics.Debug.WriteLine("Students  (password: pass)");
            foreach (var email in sampleEmails)
                System.Diagnostics.Debug.WriteLine($"  {email}");
#endif

            new LoginWindow().Show();
        }
    }
}
