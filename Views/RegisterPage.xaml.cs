using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using MiniLibraryApp.Models;
using MiniLibraryApp.Repositories;
using MiniLibraryApp.Repositories.Interfaces;
using MiniLibraryApp.Services;
using MiniLibraryApp.Services.Interfaces;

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

        IBookRepository bookRepository = new BookRepository();
        IBorrowRecordRepository borrowRecordRepository = new BorrowRecordRepository(bookRepository);
        IUserRepository userRepository = new UserRepository();
        IUserService userService = new UserService(userRepository, borrowRecordRepository);

        User newUser = new()
        {
            FullName = FullNameTextBox.Text,
            Email = EmailTextBox.Text,
            Username = UsernameTextBox.Text,
            Password = PasswordBox.Password,
            Role = "User"
        };

        bool success = userService.RegisterUser(newUser);
        if (success)
        {
            MessageBox.Show("Kayıt işlemi başarılı! Giriş sayfasına yönlendiriliyorsunuz...", 
                "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
            NavigationService?.Navigate(new LoginPage());
        }
        else
        {
            MessageBox.Show("Bu kullanıcı adı zaten kullanılıyor. Lütfen farklı bir kullanıcı adı seçin.", 
                "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        NavigationService?.Navigate(new LoginPage());
    }
}

