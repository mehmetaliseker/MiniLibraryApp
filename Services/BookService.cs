using MiniLibraryApp.Models;
using MiniLibraryApp.Repositories.Interfaces;
using MiniLibraryApp.Services.Interfaces;

namespace MiniLibraryApp.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;
    private readonly IBorrowRecordRepository _borrowRecordRepository;

    public BookService(IBookRepository bookRepository, IBorrowRecordRepository borrowRecordRepository)
    {
        _bookRepository = bookRepository;
        _borrowRecordRepository = borrowRecordRepository;
    }

    public Book? GetById(int id)
    {
        return _bookRepository.GetById(id);
    }

    public List<Book> GetAll()
    {
        return _bookRepository.GetAll();
    }

    public List<Book> GetAvailableBooks()
    {
        return _bookRepository.GetAvailableBooks();
    }

    public List<Book> Search(string searchTerm)
    {
        List<Book> byTitle = _bookRepository.SearchByTitle(searchTerm);
        List<Book> byAuthor = _bookRepository.SearchByAuthor(searchTerm);
        
        return byTitle.Concat(byAuthor).DistinctBy(b => b.Id).ToList();
    }

    public bool BorrowBook(int bookId, int userId, int daysToReturn = 14)
    {
        Book? book = _bookRepository.GetById(bookId);
        if (book == null || book.AvailableCopies <= 0)
        {
            return false;
        }

        BorrowRecord record = new()
        {
            UserId = userId,
            BookId = bookId,
            BorrowDate = DateTime.Now,
            DueDate = DateTime.Now.AddDays(daysToReturn),
            Status = "Borrowed"
        };

        bool recordAdded = _borrowRecordRepository.Add(record);
        if (recordAdded)
        {
            book.AvailableCopies--;
            _bookRepository.Update(book);
        }

        return recordAdded;
    }

    public bool ReturnBook(int recordId)
    {
        BorrowRecord? record = _borrowRecordRepository.GetById(recordId);
        if (record == null || record.Status == "Returned")
        {
            return false;
        }

        record.ReturnDate = DateTime.Now;
        record.Status = "Returned";
        bool recordUpdated = _borrowRecordRepository.Update(record);

        if (recordUpdated)
        {
            Book? book = _bookRepository.GetById(record.BookId);
            if (book != null)
            {
                book.AvailableCopies++;
                _bookRepository.Update(book);
            }
        }

        return recordUpdated;
    }
}

