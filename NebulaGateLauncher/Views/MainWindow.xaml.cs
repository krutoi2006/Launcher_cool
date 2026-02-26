using System.Windows;
using NebulaGateLauncher.Services;
using NebulaGateLauncher.Models;

namespace NebulaGateLauncher.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            var login = LoginBox.Text?.Trim();
            var pass = PasswordBox.Password;

            var user = AuthService.Authenticate(login, pass);
            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (user.Role.Equals("Admin", System.StringComparison.OrdinalIgnoreCase))
            {
                var wnd = new AdminWindow();
                wnd.Show();
            }
            else
            {
                var wnd = new UserWindow();
                wnd.Show();
            }


        }

        private void LoginBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {

        }
    }
}
