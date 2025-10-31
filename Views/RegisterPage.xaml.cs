using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace MiniLibraryApp.Views;

/// <summary>
/// Interaction logic for RegisterPage.xaml
/// </summary>
public partial class RegisterPage : Page
{
    public RegisterPage()
    {
        InitializeComponent();
        RegisterButton.Click += RegisterButton_Click;
        BackButton.Click += BackButton_Click;
    }

    private void RegisterButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(FullNameTextBox.Text) ||
            string.IsNullOrWhiteSpace(EmailTextBox.Text) ||
            string.IsNullOrWhiteSpace(UsernameTextBox.Text) ||
            string.IsNullOrWhiteSpace(PasswordBox.Password))
        {
            MessageBox.Show("Lütfen tüm alanları doldurunuz.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        MessageBox.Show("Kayıt işlemi başarılı! Giriş sayfasına yönlendiriliyorsunuz...", 
            "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
        NavigationService?.Navigate(new LoginPage());
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        NavigationService?.Navigate(new LoginPage());
    }
}

