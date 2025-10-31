using System.Windows.Controls;
using MiniLibraryApp.Repositories;
using MiniLibraryApp.Repositories.Interfaces;
using MiniLibraryApp.ViewModels;

namespace MiniLibraryApp.Views;

public partial class AdminHistoryPage : Page
{
    private readonly AdminHistoryViewModel _viewModel;

    public AdminHistoryPage()
    {
        InitializeComponent();
        
        IBookRepository bookRepository = new BookRepository();
        IBorrowRecordRepository borrowRecordRepository = new BorrowRecordRepository(bookRepository);
        
        _viewModel = new AdminHistoryViewModel(borrowRecordRepository);
        
        LoadHistory();
    }

    private void LoadHistory()
    {
        HistoryList.ItemsSource = _viewModel.GetAllHistory();
    }
}

