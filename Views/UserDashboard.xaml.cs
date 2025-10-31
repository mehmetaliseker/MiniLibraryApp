using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace MiniLibraryApp.Views;

/// <summary>
/// Interaction logic for UserDashboard.xaml
/// </summary>
public partial class UserDashboard : Page
{
    public UserDashboard()
    {
        InitializeComponent();
        LogoutButton.Click += LogoutButton_Click;
        MyBooksButton.Click += MyBooksButton_Click;
        BorrowReturnButton.Click += BorrowReturnButton_Click;
        ProfileButton.Click += ProfileButton_Click;
    }

    private void MyBooksButton_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Kitaplarım sayfası yakında eklenecek.", "Bilgi", 
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void BorrowReturnButton_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Kitap al/İade et sayfası yakında eklenecek.", "Bilgi", 
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void ProfileButton_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Profil sayfası yakında eklenecek.", "Bilgi", 
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        var result = MessageBox.Show("Çıkış yapmak istediğinize emin misiniz?", "Çıkış", 
            MessageBoxButton.YesNo, MessageBoxImage.Question);
        
        if (result == MessageBoxResult.Yes)
        {
            NavigationService?.Navigate(new LoginPage());
        }
    }
}

