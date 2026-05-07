using System.Windows;
using WpfGradesCenter.ViewModels;

namespace WpfGradesCenter.Views
{
    public partial class TeacherWindow : Window
    {
        public TeacherWindow()
        {
            InitializeComponent();
            Loaded += async (_, _) => await InitAsync();
        }

        private async Task InitAsync()
        {
            var vm = await TeacherViewModel.CreateAsync();

            vm.ClassTableRequested += async (subject, teacherEmail) =>
            {
                var ctvm = await ClassTableViewModel.CreateAsync(subject, teacherEmail);
                var win  = new ClassTableWindow(ctvm) { Owner = this };
                win.ShowDialog();
            };

            vm.DistributionRequested += state =>
            {
                var win = new DistributionWindow(state) { Owner = this };
                win.ShowDialog();
            };

            DataContext = vm;
            Title = $"GradesCenter — {vm.TeacherName}";
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            UserSession.Logout();
            new LoginWindow().Show();
            Close();
        }
    }
}
