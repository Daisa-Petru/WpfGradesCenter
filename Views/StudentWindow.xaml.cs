using System.Windows;
using WpfGradesCenter.ViewModels;

namespace WpfGradesCenter.Views
{
    public partial class StudentWindow : Window
    {
        public StudentWindow()
        {
            InitializeComponent();
            Loaded += async (_, _) => await InitAsync();
        }

        private async Task InitAsync()
        {
            var vm = await StudentViewModel.CreateAsync();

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
