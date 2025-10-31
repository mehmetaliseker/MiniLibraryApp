using MiniLibraryApp.Models;
using MiniLibraryApp.Repositories.Interfaces;

namespace MiniLibraryApp.Repositories;

public class BorrowRecordRepository : IBorrowRecordRepository
{
    private static List<BorrowRecord> _records = new()
    {
        new BorrowRecord
        {
            Id = 1,
            UserId = 2,
            BookId = 1,
            BorrowDate = new DateTime(2024, 3, 1),
            DueDate = new DateTime(2024, 3, 15),
            ReturnDate = null,
            Status = "Borrowed",
            CreatedAt = new DateTime(2024, 3, 1)
        },
        new BorrowRecord
        {
            Id = 2,
            UserId = 2,
            BookId = 2,
            BorrowDate = new DateTime(2024, 3, 5),
            DueDate = new DateTime(2024, 3, 20),
            ReturnDate = null,
            Status = "Borrowed",
            CreatedAt = new DateTime(2024, 3, 5)
        }
    };
    private static int _nextId = 3;
    private readonly IBookRepository _bookRepository;

    public BorrowRecordRepository(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
        LoadBookDetails();
    }

    private void LoadBookDetails()
    {
        foreach (BorrowRecord record in _records)
        {
            record.Book = _bookRepository.GetById(record.BookId);
        }
    }

    public BorrowRecord? GetById(int id)
    {
        BorrowRecord? record = _records.FirstOrDefault(r => r.Id == id);
        if (record != null)
        {
            record.Book = _bookRepository.GetById(record.BookId);
        }
        return record;
    }

    public List<BorrowRecord> GetAll()
    {
        foreach (BorrowRecord record in _records)
        {
            record.Book = _bookRepository.GetById(record.BookId);
        }
        return _records.ToList();
    }

    public List<BorrowRecord> GetByUserId(int userId)
    {
        List<BorrowRecord> records = _records.Where(r => r.UserId == userId).ToList();
        foreach (BorrowRecord record in records)
        {
            record.Book = _bookRepository.GetById(record.BookId);
        }
        return records;
    }

    public List<BorrowRecord> GetActiveByUserId(int userId)
    {
        List<BorrowRecord> records = _records.Where(r => r.UserId == userId && r.Status == "Borrowed").ToList();
        foreach (BorrowRecord record in records)
        {
            record.Book = _bookRepository.GetById(record.BookId);
        }
        return records;
    }

    public List<BorrowRecord> GetByBookId(int bookId)
    {
        return _records.Where(r => r.BookId == bookId).ToList();
    }

    public List<BorrowHistory> GetHistoryByUserId(int userId)
    {
        List<BorrowRecord> records = _records.Where(r => r.UserId == userId).ToList();
        
        return records.Select(record =>
        {
            Book? book = _bookRepository.GetById(record.BookId);
            return new BorrowHistory
            {
                Id = record.Id,
                UserId = record.UserId,
                BookId = record.BookId,
                BookTitle = book?.Title ?? "Bilinmeyen Kitap",
                BookAuthor = book?.Author ?? "Bilinmeyen Yazar",
                BorrowDate = record.BorrowDate,
                DueDate = record.DueDate,
                ReturnDate = record.ReturnDate,
                Status = record.Status,
                CreatedAt = record.CreatedAt
            };
        }).ToList();
    }

    public bool Add(BorrowRecord record)
    {
        record.Id = _nextId++;
        record.CreatedAt = DateTime.Now;
        _records.Add(record);
        return true;
    }

    public bool Update(BorrowRecord record)
    {
        BorrowRecord? existingRecord = GetById(record.Id);
        if (existingRecord == null)
        {
            return false;
        }

        existingRecord.BorrowDate = record.BorrowDate;
        existingRecord.DueDate = record.DueDate;
        existingRecord.ReturnDate = record.ReturnDate;
        existingRecord.Status = record.Status;
        existingRecord.UpdatedAt = DateTime.Now;
        
        return true;
    }

    public bool Delete(int id)
    {
        BorrowRecord? record = GetById(id);
        if (record == null)
        {
            return false;
        }

        _records.Remove(record);
        return true;
    }
}

