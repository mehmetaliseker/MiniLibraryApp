using MiniLibraryApp.Models;
using MiniLibraryApp.Repositories.Interfaces;
using MiniLibraryApp.Services.Interfaces;

namespace MiniLibraryApp.ViewModels;

public class AdminBookViewModel
{
    private readonly IBookService _bookService;
    private readonly IBorrowRecordRepository _borrowRecordRepository;
    private readonly IBookRepository _bookRepository;

    public AdminBookViewModel(IBookService bookService, IBorrowRecordRepository borrowRecordRepository, IBookRepository bookRepository)
    {
        _bookService = bookService;
        _borrowRecordRepository = borrowRecordRepository;
        _bookRepository = bookRepository;
    }

    public List<Book> GetAllBooks()
    {
        return _bookService.GetAll();
    }

    public List<Book> GetBooksByTitle(string title)
    {
        return _bookService.Search(title);
    }

    public bool AddBook(Book book)
    {
        return _bookRepository.Add(book);
    }

    public bool UpdateBook(Book book)
    {
        return _bookRepository.Update(book);
    }

    public bool DeleteBook(int bookId)
    {
        return _bookRepository.Delete(bookId);
    }

    public List<BorrowRecord> GetAllBorrowRecords()
    {
        return _borrowRecordRepository.GetAll();
    }
}

