using System.Windows;
using WpfGradesCenter.ViewModels;

namespace WpfGradesCenter.Views
{
    public partial class StudentWindow : Window
    {
        public StudentWindow()
        {
            InitializeComponent();
            var vm = new StudentViewModel();

            // Open DistributionWindow modally whenever the VM requests it
            vm.DistributionRequested += state =>
            {
                var win = new DistributionWindow(state) { Owner = this };
                win.ShowDialog();
            };

            DataContext = vm;
            Title = $"GradesCenter — {vm.StudentName}";
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            UserSession.Logout();
            new LoginWindow().Show();
            Close();
        }
    }
}
