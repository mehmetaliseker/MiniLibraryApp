using MiniLibraryApp.Models;
using MiniLibraryApp.Services.Interfaces;

namespace MiniLibraryApp.ViewModels;

public class MyBooksViewModel
{
    private readonly IUserService _userService;
    private readonly IBookService _bookService;
    public int CurrentUserId { get; set; }

    public MyBooksViewModel(IUserService userService, IBookService bookService)
    {
        _userService = userService;
        _bookService = bookService;
    }

    public List<BorrowRecord> GetUserBorrowedBooks()
    {
        return _userService.GetUserBooks(CurrentUserId);
    }

    public bool ReturnBook(int recordId)
    {
        return _bookService.ReturnBook(recordId);
    }
}

