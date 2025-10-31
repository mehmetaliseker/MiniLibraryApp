using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using MiniLibraryApp.Repositories;
using MiniLibraryApp.Repositories.Interfaces;
using MiniLibraryApp.Services;
using MiniLibraryApp.Services.Interfaces;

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
        string username = UsernameTextBox.Text;
        string password = PasswordBox.Password;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show("Lütfen kullanıcı adı ve şifre giriniz.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        IBookRepository bookRepository = new BookRepository();
        IBorrowRecordRepository borrowRecordRepository = new BorrowRecordRepository(bookRepository);
        IUserRepository userRepository = new UserRepository();
        IUserService userService = new UserService(userRepository, borrowRecordRepository);

        Models.User? user = userService.ValidateUser(username, password);
        if (user == null)
        {
            MessageBox.Show("Kullanıcı adı veya şifre hatalı.", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        Page targetPage;
        if (user.Role == "Admin")
        {
            targetPage = new AdminDashboard();
        }
        else
        {
            targetPage = new UserDashboard(user.Id);
        }

        NavigationService?.Navigate(targetPage);
    }

    private void RegisterButton_Click(object sender, RoutedEventArgs e)
    {
        NavigationService?.Navigate(new RegisterPage());
    }
}

