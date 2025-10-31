using MiniLibraryApp.Models;
using MiniLibraryApp.Services.Interfaces;

namespace MiniLibraryApp.ViewModels;

public class BorrowReturnViewModel
{
    private readonly IBookService _bookService;
    private readonly IUserService _userService;
    public int CurrentUserId { get; set; }

    public BorrowReturnViewModel(IBookService bookService, IUserService userService)
    {
        _bookService = bookService;
        _userService = userService;
    }

    public List<Book> GetAvailableBooks()
    {
        return _bookService.GetAvailableBooks();
    }

    public List<Book> SearchBooks(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return GetAvailableBooks();
        }
        return _bookService.Search(searchTerm);
    }

    public bool BorrowBook(int bookId)
    {
        return _bookService.BorrowBook(bookId, CurrentUserId);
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

