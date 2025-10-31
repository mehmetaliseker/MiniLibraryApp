using System.Windows.Controls;
using MiniLibraryApp.Models;
using MiniLibraryApp.Repositories;
using MiniLibraryApp.Repositories.Interfaces;
using MiniLibraryApp.Services;
using MiniLibraryApp.Services.Interfaces;
using MiniLibraryApp.ViewModels;

namespace MiniLibraryApp.Views;

public partial class ProfilePage : Page
{
    private readonly ProfileViewModel _viewModel;

    public ProfilePage(int userId)
    {
        InitializeComponent();
        
        IBookRepository bookRepository = new BookRepository();
        IBorrowRecordRepository borrowRecordRepository = new BorrowRecordRepository(bookRepository);
        IUserRepository userRepository = new UserRepository();
        
        IUserService userService = new UserService(userRepository, borrowRecordRepository);
        
        _viewModel = new ProfileViewModel(userService)
        {
            CurrentUserId = userId
        };
        
        LoadProfile();
    }

    private void LoadProfile()
    {
        User? user = _viewModel.GetCurrentUser();
        if (user != null)
        {
            FullNameText.Text = user.FullName;
            UsernameText.Text = user.Username;
            EmailText.Text = user.Email;
            RoleText.Text = user.Role;
        }

        HistoryList.ItemsSource = _viewModel.GetUserHistory();
    }
}

