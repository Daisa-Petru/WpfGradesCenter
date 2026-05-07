using System.Windows;
using WpfGradesCenter.Data;
using WpfGradesCenter.Repositories;
using WpfGradesCenter.Views;

namespace WpfGradesCenter
{
    public partial class App : Application
    {
        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

#if USE_API
            var client    = new System.Net.Http.HttpClient { BaseAddress = new Uri("http://localhost:5044/") };
            var gradeRepo = new HttpGradeRepository(client);
            var userRepo  = new HttpUserRepository(client);
            UserSession.Initialize(userRepo, gradeRepo);
#else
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
#endif

            new LoginWindow().Show();
        }
    }
}
