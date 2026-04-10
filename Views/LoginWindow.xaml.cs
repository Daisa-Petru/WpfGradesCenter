using System.Windows;
using System.Windows.Input;
using WpfGradesCenter.Models;
using WpfGradesCenter.ViewModels;

namespace WpfGradesCenter.Views
{
    public partial class LoginWindow : Window
    {
        private readonly LoginViewModel _vm;

        public LoginWindow()
        {
            InitializeComponent();
            _vm = new LoginViewModel();
            _vm.LoginSucceeded += OnLoginSucceeded;
            DataContext = _vm;
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e) =>
            _vm.TryLogin(PasswordBox.Password);

        // Allow pressing Enter in either field to submit
        private void InputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                _vm.TryLogin(PasswordBox.Password);
        }

        private void OnLoginSucceeded(object? sender, User user)
        {
            Window next = user switch
            {
                Student => new StudentWindow(),
                Teacher => new TeacherWindow(),
                _       => throw new InvalidOperationException("Unknown user type")
            };

            next.Show();
            Close();
        }
    }
}
