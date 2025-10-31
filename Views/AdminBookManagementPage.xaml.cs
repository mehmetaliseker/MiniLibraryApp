using System.Windows;
using System.Windows.Controls;
using MiniLibraryApp.Models;
using MiniLibraryApp.Repositories;
using MiniLibraryApp.Repositories.Interfaces;
using MiniLibraryApp.Services;
using MiniLibraryApp.Services.Interfaces;
using MiniLibraryApp.ViewModels;

namespace MiniLibraryApp.Views;

public partial class AdminBookManagementPage : Page
{
    private readonly AdminBookViewModel _viewModel;

    public AdminBookManagementPage()
    {
        InitializeComponent();
        
        IBookRepository bookRepository = new BookRepository();
        IBorrowRecordRepository borrowRecordRepository = new BorrowRecordRepository(bookRepository);
        IUserRepository userRepository = new UserRepository();
        
        IBookService bookService = new BookService(bookRepository, borrowRecordRepository);
        IUserService userService = new UserService(userRepository, borrowRecordRepository);
        
        _viewModel = new AdminBookViewModel(bookService, borrowRecordRepository, bookRepository);
        
        LoadBooks();
    }

    private void LoadBooks()
    {
        BooksList.ItemsSource = _viewModel.GetAllBooks();
    }

    private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        string searchTerm = SearchTextBox.Text;
        List<Book> results = _viewModel.GetBooksByTitle(searchTerm);
        BooksList.ItemsSource = results;
    }

    private void SearchButton_Click(object sender, RoutedEventArgs e)
    {
        string searchTerm = SearchTextBox.Text;
        List<Book> results = _viewModel.GetBooksByTitle(searchTerm);
        BooksList.ItemsSource = results;
    }

    private void DeleteBookButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is int bookId)
        {
            MessageBoxResult result = MessageBox.Show("Kitabı silmek istediğinize emin misiniz?", 
                "Silme Onayı", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            
            if (result == MessageBoxResult.Yes)
            {
                bool success = _viewModel.DeleteBook(bookId);
                if (success)
                {
                    MessageBox.Show("Kitap başarıyla silindi.", "Başarılı", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadBooks();
                }
                else
                {
                    MessageBox.Show("Kitap silinemedi.", "Hata", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}

