using CoffeeShop.Helpers;
using CoffeeShop.Repositories;
using System.Windows;
using System.Windows.Input;

namespace CoffeeShop.Views
{
    public partial class LoginWindow : Window
    {
        private readonly EmployeeRepository _repo = new();

        public LoginWindow() => InitializeComponent();

        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed) DragMove();
        }

        private void CloseBtn_Click(object sender, RoutedEventArgs e) =>
            Application.Current.Shutdown();

        private void Field_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) _ = AttemptLoginAsync();
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e) =>
            _ = AttemptLoginAsync();

        private async System.Threading.Tasks.Task AttemptLoginAsync()
        {
            ErrorBanner.Visibility = Visibility.Collapsed;
            var user = await _repo.LoginAsync(TxtUsername.Text.Trim(), TxtPassword.Password);
            if (user == null)
            {
                TxtError.Text          = "Invalid username or password. Please try again.";
                ErrorBanner.Visibility = Visibility.Visible;
                return;
            }
            AppSession.CurrentUser = user;
            new MainWindow().Show();
            Close();
        }
    }
}
