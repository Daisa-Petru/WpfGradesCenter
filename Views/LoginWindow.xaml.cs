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

        private async void LoginButton_Click(object sender, RoutedEventArgs e) =>
            await _vm.TryLoginAsync(PasswordBox.Password);

        private async void InputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                await _vm.TryLoginAsync(PasswordBox.Password);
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
