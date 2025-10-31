using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace MiniLibraryApp.Views;

/// <summary>
/// Interaction logic for AdminDashboard.xaml
/// </summary>
public partial class AdminDashboard : Page
{
    public AdminDashboard()
    {
        InitializeComponent();
        LogoutButton.Click += LogoutButton_Click;
        BookManagementButton.Click += BookManagementButton_Click;
        MemberManagementButton.Click += MemberManagementButton_Click;
        BorrowHistoryButton.Click += BorrowHistoryButton_Click;
    }

    private void BookManagementButton_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Kitap yönetimi sayfası yakında eklenecek.", "Bilgi", 
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void MemberManagementButton_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Üye yönetimi sayfası yakında eklenecek.", "Bilgi", 
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void BorrowHistoryButton_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Ödünç geçmişi sayfası yakında eklenecek.", "Bilgi", 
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

