using MiniLibraryApp.Models;

namespace MiniLibraryApp.Repositories.Interfaces;

public interface IBookRepository
{
    Book? GetById(int id);
    List<Book> GetAll();
    List<Book> GetAvailableBooks();
    List<Book> SearchByTitle(string title);
    List<Book> SearchByAuthor(string author);
    bool Add(Book book);
    bool Update(Book book);
    bool Delete(int id);
}

