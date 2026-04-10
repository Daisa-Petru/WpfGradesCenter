using System.Windows;
using WpfGradesCenter.ViewModels;

namespace WpfGradesCenter.Views
{
    public partial class TeacherWindow : Window
    {
        public TeacherWindow()
        {
            InitializeComponent();
            var vm = new TeacherViewModel();

            vm.ClassTableRequested += classTableVm =>
            {
                var win = new ClassTableWindow(classTableVm) { Owner = this };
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
