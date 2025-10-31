using MiniLibraryApp.Models;

namespace MiniLibraryApp.Repositories.Interfaces;

public interface IBorrowRecordRepository
{
    BorrowRecord? GetById(int id);
    List<BorrowRecord> GetAll();
    List<BorrowRecord> GetByUserId(int userId);
    List<BorrowRecord> GetActiveByUserId(int userId);
    List<BorrowRecord> GetByBookId(int bookId);
    List<BorrowHistory> GetHistoryByUserId(int userId);
    bool Add(BorrowRecord record);
    bool Update(BorrowRecord record);
    bool Delete(int id);
}

