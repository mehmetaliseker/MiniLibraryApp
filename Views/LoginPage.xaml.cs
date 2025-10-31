using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace MiniLibraryApp.Views;

/// <summary>
/// Interaction logic for LoginPage.xaml
/// </summary>
public partial class LoginPage : Page
{
    public LoginPage()
    {
        InitializeComponent();
        LoginButton.Click += LoginButton_Click;
        RegisterButton.Click += RegisterButton_Click;
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        // Basit kontrol - admin/admin için AdminDashboard, diğerleri için UserDashboard
        string username = UsernameTextBox.Text;
        string password = PasswordBox.Password;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show("Lütfen kullanıcı adı ve şifre giriniz.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        Page targetPage;
        if (username.ToLower() == "admin" && password == "admin")
        {
            targetPage = new AdminDashboard();
        }
        else
        {
            targetPage = new UserDashboard();
        }

        NavigationService?.Navigate(targetPage);
    }

    private void RegisterButton_Click(object sender, RoutedEventArgs e)
    {
        NavigationService?.Navigate(new RegisterPage());
    }
}

