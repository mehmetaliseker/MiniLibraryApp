using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace MiniLibraryApp.Views;

/// <summary>
/// Interaction logic for UserDashboard.xaml
/// </summary>
public partial class UserDashboard : Page
{
    private int _userId;

    public UserDashboard(int userId)
    {
        InitializeComponent();
        _userId = userId;
        LogoutButton.Click += LogoutButton_Click;
        MyBooksButton.Click += MyBooksButton_Click;
        BorrowReturnButton.Click += BorrowReturnButton_Click;
        ProfileButton.Click += ProfileButton_Click;
        
        LoadHomePage();
    }

    private void LoadHomePage()
    {
        ContentFrame.Navigate(new MyBooksPage(_userId));
    }

    private void MyBooksButton_Click(object sender, RoutedEventArgs e)
    {
        ContentFrame.Navigate(new MyBooksPage(_userId));
    }

    private void BorrowReturnButton_Click(object sender, RoutedEventArgs e)
    {
        ContentFrame.Navigate(new BorrowReturnPage(_userId));
    }

    private void ProfileButton_Click(object sender, RoutedEventArgs e)
    {
        ContentFrame.Navigate(new ProfilePage(_userId));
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

