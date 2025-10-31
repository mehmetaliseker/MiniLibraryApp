using System.Windows;
using System.Windows.Controls;
using MiniLibraryApp.Repositories;
using MiniLibraryApp.Repositories.Interfaces;
using MiniLibraryApp.Services;
using MiniLibraryApp.Services.Interfaces;
using MiniLibraryApp.ViewModels;

namespace MiniLibraryApp.Views;

public partial class AdminMemberManagementPage : Page
{
    private readonly AdminMemberViewModel _viewModel;

    public AdminMemberManagementPage()
    {
        InitializeComponent();
        
        IBookRepository bookRepository = new BookRepository();
        IBorrowRecordRepository borrowRecordRepository = new BorrowRecordRepository(bookRepository);
        IUserRepository userRepository = new UserRepository();
        
        IUserService userService = new UserService(userRepository, borrowRecordRepository);
        
        _viewModel = new AdminMemberViewModel(userService);
        
        LoadMembers();
    }

    private void LoadMembers()
    {
        MembersList.ItemsSource = _viewModel.GetAllMembers();
    }

    private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        string searchTerm = SearchTextBox.Text;
        MembersList.ItemsSource = _viewModel.SearchMembers(searchTerm);
    }

    private void SearchButton_Click(object sender, RoutedEventArgs e)
    {
        string searchTerm = SearchTextBox.Text;
        MembersList.ItemsSource = _viewModel.SearchMembers(searchTerm);
    }
}

