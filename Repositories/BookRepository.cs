using MiniLibraryApp.Models;
using MiniLibraryApp.Repositories.Interfaces;

namespace MiniLibraryApp.Repositories;

public class BookRepository : IBookRepository
{
    private static List<Book> _books = new()
    {
        new Book
        {
            Id = 1,
            Title = "Suç ve Ceza",
            Author = "Fyodor Dostoyevski",
            ISBN = "978-975-08-1234-5",
            TotalCopies = 5,
            AvailableCopies = 3,
            PublishedDate = new DateTime(1866, 1, 1),
            CreatedAt = DateTime.Now
        },
        new Book
        {
            Id = 2,
            Title = "1984",
            Author = "George Orwell",
            ISBN = "978-975-08-2345-6",
            TotalCopies = 3,
            AvailableCopies = 1,
            PublishedDate = new DateTime(1949, 6, 8),
            CreatedAt = DateTime.Now
        },
        new Book
        {
            Id = 3,
            Title = "Savaş ve Barış",
            Author = "Lev Tolstoy",
            ISBN = "978-975-08-3456-7",
            TotalCopies = 4,
            AvailableCopies = 4,
            PublishedDate = new DateTime(1869, 1, 1),
            CreatedAt = DateTime.Now
        },
        new Book
        {
            Id = 4,
            Title = "Sefiller",
            Author = "Victor Hugo",
            ISBN = "978-975-08-4567-8",
            TotalCopies = 2,
            AvailableCopies = 2,
            PublishedDate = new DateTime(1862, 1, 1),
            CreatedAt = DateTime.Now
        },
        new Book
        {
            Id = 5,
            Title = "İnce Memed",
            Author = "Yaşar Kemal",
            ISBN = "978-975-08-5678-9",
            TotalCopies = 6,
            AvailableCopies = 6,
            PublishedDate = new DateTime(1955, 1, 1),
            CreatedAt = DateTime.Now
        }
    };
    private static int _nextId = 6;

    public Book? GetById(int id)
    {
        return _books.FirstOrDefault(b => b.Id == id);
    }

    public List<Book> GetAll()
    {
        return _books.ToList();
    }

    public List<Book> GetAvailableBooks()
    {
        return _books.Where(b => b.AvailableCopies > 0).ToList();
    }

    public List<Book> SearchByTitle(string title)
    {
        return _books.Where(b => b.Title.Contains(title, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public List<Book> SearchByAuthor(string author)
    {
        return _books.Where(b => b.Author.Contains(author, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public bool Add(Book book)
    {
        book.Id = _nextId++;
        book.CreatedAt = DateTime.Now;
        _books.Add(book);
        return true;
    }

    public bool Update(Book book)
    {
        Book? existingBook = GetById(book.Id);
        if (existingBook == null)
        {
            return false;
        }

        existingBook.Title = book.Title;
        existingBook.Author = book.Author;
        existingBook.ISBN = book.ISBN;
        existingBook.TotalCopies = book.TotalCopies;
        existingBook.AvailableCopies = book.AvailableCopies;
        existingBook.PublishedDate = book.PublishedDate;
        existingBook.UpdatedAt = DateTime.Now;
        
        return true;
    }

    public bool Delete(int id)
    {
        Book? book = GetById(id);
        if (book == null)
        {
            return false;
        }

        _books.Remove(book);
        return true;
    }
}

