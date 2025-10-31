using System.Windows;
using System.Windows.Controls;
using MiniLibraryApp.Models;
using MiniLibraryApp.Repositories;
using MiniLibraryApp.Repositories.Interfaces;
using MiniLibraryApp.Services;
using MiniLibraryApp.Services.Interfaces;
using MiniLibraryApp.ViewModels;

namespace MiniLibraryApp.Views;

public partial class BorrowReturnPage : Page
{
    private readonly BorrowReturnViewModel _viewModel;

    public BorrowReturnPage(int userId)
    {
        InitializeComponent();
        
        IBookRepository bookRepository = new BookRepository();
        IBorrowRecordRepository borrowRecordRepository = new BorrowRecordRepository(bookRepository);
        IUserRepository userRepository = new UserRepository();
        
        IBookService bookService = new BookService(bookRepository, borrowRecordRepository);
        IUserService userService = new UserService(userRepository, borrowRecordRepository);
        
        _viewModel = new BorrowReturnViewModel(bookService, userService)
        {
            CurrentUserId = userId
        };
        
        LoadData();
    }

    private void LoadData()
    {
        AvailableBooksList.ItemsSource = _viewModel.GetAvailableBooks();
        BorrowedBooksList.ItemsSource = _viewModel.GetUserBorrowedBooks();
    }

    private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        string searchTerm = SearchTextBox.Text;
        List<Book> results = _viewModel.SearchBooks(searchTerm);
        AvailableBooksList.ItemsSource = results;
    }

    private void SearchButton_Click(object sender, RoutedEventArgs e)
    {
        string searchTerm = SearchTextBox.Text;
        List<Book> results = _viewModel.SearchBooks(searchTerm);
        AvailableBooksList.ItemsSource = results;
    }

    private void BorrowBookButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is int bookId)
        {
            MessageBoxResult result = MessageBox.Show("Kitabı ödünç almak istediğinize emin misiniz?", 
                "Ödünç Alma Onayı", MessageBoxButton.YesNo, MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                bool success = _viewModel.BorrowBook(bookId);
                if (success)
                {
                    MessageBox.Show("Kitap başarıyla ödünç alındı. İade tarihiniz 14 gün sonrasıdır.", 
                        "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Kitap ödünç alınamadı. Lütfen daha sonra tekrar deneyin.", 
                        "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }

    private void ReturnBookButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is int recordId)
        {
            MessageBoxResult result = MessageBox.Show("Kitabı iade etmek istediğinize emin misiniz?", 
                "İade Onayı", MessageBoxButton.YesNo, MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                bool success = _viewModel.ReturnBook(recordId);
                if (success)
                {
                    MessageBox.Show("Kitap başarıyla iade edildi.", "Başarılı", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadData();
                }
                else
                {
                    MessageBox.Show("İade işlemi başarısız oldu.", "Hata", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}

