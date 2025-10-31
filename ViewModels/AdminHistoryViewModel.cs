using MiniLibraryApp.Models;
using MiniLibraryApp.Repositories.Interfaces;

namespace MiniLibraryApp.ViewModels;

public class AdminHistoryViewModel
{
    private readonly IBorrowRecordRepository _borrowRecordRepository;

    public AdminHistoryViewModel(IBorrowRecordRepository borrowRecordRepository)
    {
        _borrowRecordRepository = borrowRecordRepository;
    }

    public List<BorrowRecord> GetAllHistory()
    {
        return _borrowRecordRepository.GetAll();
    }
}

