using SupplySystemClient.ViewModels;
using SupplySystemClient.Views;
using System.Windows;

namespace SupplySystem.Client.Views
{
    public partial class LoginWindow : Window
    {
        private readonly LoginViewModel _viewModel;
        private object txtUsername;
        private object txtPassword;

        public LoginWindow()
        {
            InitializeComponent();
            _viewModel = new LoginViewModel();
            DataContext = _viewModel;
            _viewModel.LoginSuccessful += OnLoginSuccessful;
        }

        private void InitializeComponent()
        {
            throw new NotImplementedException();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.Username = txtUsername.Text;
            _viewModel.Password = txtPassword.Password;
            _viewModel.LoginCommand.Execute(null);
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            var registerWindow = new RegisterWindow();
            registerWindow.ShowDialog();
        }

        private void OnLoginSuccessful()
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}