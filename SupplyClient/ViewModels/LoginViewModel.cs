using SupplySystem.Client.Services;
using SupplySystemClient.Models;
using SupplySystemClient.Services;
using System.Windows.Input;

namespace SupplySystem.Client.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly ApiService _apiService;
        private string _username;
        private string _password;
        private string _errorMessage;

        public string Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }

        private void SetProperty(ref string username, string value)
        {
            throw new NotImplementedException();
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public ICommand LoginCommand { get; }
        public event Action LoginSuccessful;

        public LoginViewModel()
        {
            _apiService = new ApiService();
            LoginCommand = new RelayCommand(async () => await LoginAsync());
        }

        private async Task LoginAsync()
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Введите логин и пароль";
                return;
            }

            try
            {
                var loginData = new { Username, Password };
                var response = await _apiService.PostAsync<AuthResponse>("api/auth/login", loginData);

                if (response != null)
                {
                    AppSettings.Token = response.Token;
                    AppSettings.CurrentUser = new CurrentUser
                    {
                        Username = response.Username,
                        Role = response.Role,
                        FullName = response.FullName
                    };

                    ErrorMessage = null;
                    LoginSuccessful?.Invoke();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка входа: {ex.Message}";
            }
        }
    }

    internal class AuthResponse
    {
    }

    public class BaseViewModel
    {
    }
}