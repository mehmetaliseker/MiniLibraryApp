using System.Windows;
using System.Windows.Controls;
using MiniLibraryApp.Models;
using MiniLibraryApp.Repositories;
using MiniLibraryApp.Repositories.Interfaces;
using MiniLibraryApp.Services;
using MiniLibraryApp.Services.Interfaces;
using MiniLibraryApp.ViewModels;

namespace MiniLibraryApp.Views;

public partial class MyBooksPage : Page
{
    private readonly MyBooksViewModel _viewModel;

    public MyBooksPage(int userId)
    {
        InitializeComponent();
        
        IBookRepository bookRepository = new BookRepository();
        IBorrowRecordRepository borrowRecordRepository = new BorrowRecordRepository(bookRepository);
        IUserRepository userRepository = new UserRepository();
        
        IBookService bookService = new BookService(bookRepository, borrowRecordRepository);
        IUserService userService = new UserService(userRepository, borrowRecordRepository);
        
        _viewModel = new MyBooksViewModel(userService, bookService)
        {
            CurrentUserId = userId
        };
        
        LoadBooks();
    }

    private void LoadBooks()
    {
        BooksList.ItemsSource = _viewModel.GetUserBorrowedBooks();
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
                    LoadBooks();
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

