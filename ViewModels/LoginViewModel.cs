using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using WpfGradesCenter.Models;

namespace WpfGradesCenter.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        //  Bindable properties ─

        private string _email = string.Empty;
        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); ClearError(); }
        }

        private string? _errorMessage;
        public string? ErrorMessage
        {
            get => _errorMessage;
            private set { _errorMessage = value; OnPropertyChanged(); OnPropertyChanged(nameof(HasError)); }
        }

        public bool HasError => !string.IsNullOrEmpty(_errorMessage);

        //  Events 

        /// <summary>Fired after a successful login. Carries the authenticated user.</summary>
        public event EventHandler<User>? LoginSucceeded;

        //  Commands 

        // LoginCommand is not used directly (password can't be bound from PasswordBox),
        // but exposed so the View can also trigger via Enter key on the email field.
        public ICommand LoginCommand { get; }

        private Action? _getPassword;

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(() => _getPassword?.Invoke());
        }

        /// <summary>
        /// Called by the View's code-behind, which extracts the password from PasswordBox
        /// and passes it here. This is the standard WPF pattern for PasswordBox.
        /// </summary>
        public async Task TryLoginAsync(string password)
        {
            if (string.IsNullOrWhiteSpace(Email))
            {
                ErrorMessage = "Please enter your email.";
                return;
            }
            if (string.IsNullOrWhiteSpace(password))
            {
                ErrorMessage = "Please enter your password.";
                return;
            }

            var user = await UserSession.UserRepository.GetUserByEmail(Email.Trim());

            if (user is null || user.Password != password)
            {
                ErrorMessage = "Invalid email or password.";
                return;
            }

            UserSession.Login(user);
            LoginSucceeded?.Invoke(this, user);
        }

        /// <summary>Lets the View register a delegate that reads PasswordBox.Password.</summary>
        public void SetPasswordProvider(Action getPasswordCallback) =>
            _getPassword = getPasswordCallback;

        private void ClearError() => ErrorMessage = null;

        //  INotifyPropertyChanged 

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
