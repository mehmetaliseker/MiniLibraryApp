using MiniLibraryApp.Models;

namespace MiniLibraryApp.Services.Interfaces;

public interface IBookService
{
    Book? GetById(int id);
    List<Book> GetAll();
    List<Book> GetAvailableBooks();
    List<Book> Search(string searchTerm);
    bool BorrowBook(int bookId, int userId, int daysToReturn = 14);
    bool ReturnBook(int recordId);
}

