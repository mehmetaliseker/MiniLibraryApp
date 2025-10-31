using System.Windows.Controls;
using MiniLibraryApp.Models;
using MiniLibraryApp.Repositories;
using MiniLibraryApp.Repositories.Interfaces;
using MiniLibraryApp.Services;
using MiniLibraryApp.Services.Interfaces;

namespace MiniLibraryApp.Views;

public partial class AdminHomeUserControl : UserControl
{
    public AdminHomeUserControl()
    {
        InitializeComponent();
        LoadStatistics();
    }

    private void LoadStatistics()
    {
        IBookRepository bookRepository = new BookRepository();
        IBorrowRecordRepository borrowRecordRepository = new BorrowRecordRepository(bookRepository);
        IUserRepository userRepository = new UserRepository();
        
        IBookService bookService = new BookService(bookRepository, borrowRecordRepository);
        IUserService userService = new UserService(userRepository, borrowRecordRepository);
        
        List<Book> allBooks = bookService.GetAll();
        List<User> allMembers = userService.GetAllUsers();
        List<BorrowRecord> allRecords = borrowRecordRepository.GetAll();
        List<BorrowRecord> activeRecords = allRecords.Where(r => r.Status == "Borrowed").ToList();
        
        TotalBooksText.Text = allBooks.Count.ToString();
        TotalMembersText.Text = allMembers.Count.ToString();
        BorrowedCountText.Text = activeRecords.Count.ToString();
        
        List<string> recentActivities = new();
        foreach (BorrowRecord record in allRecords.Take(5))
        {
            Book? book = bookRepository.GetById(record.BookId);
            User? user = userRepository.GetById(record.UserId);
            
            if (book != null && user != null)
            {
                string activity = $"📖 {user.FullName} - '{book.Title}' kitabını ödünç aldı ({record.BorrowDate:dd.MM.yyyy})";
                recentActivities.Add(activity);
            }
        }
        
        if (recentActivities.Count == 0)
        {
            recentActivities.Add("Henüz aktivite yok.");
        }
        
        RecentActivitiesList.ItemsSource = recentActivities;
    }
}

