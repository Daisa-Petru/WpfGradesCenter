using System.Windows;

namespace WpfGradesCenter.Views
{
    public partial class PlaceholderWindow : Window
    {
        public PlaceholderWindow(string roleLabel)
        {
            InitializeComponent();
            Title = $"GradesCenter — {roleLabel}";
            RoleLabel.Text = roleLabel;
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            UserSession.Logout();
            new LoginWindow().Show();
            Close();
        }
    }
}
