using MiniLibraryApp.Models;
using MiniLibraryApp.Repositories.Interfaces;
using MiniLibraryApp.Services.Interfaces;

namespace MiniLibraryApp.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IBorrowRecordRepository _borrowRecordRepository;

    public UserService(IUserRepository userRepository, IBorrowRecordRepository borrowRecordRepository)
    {
        _userRepository = userRepository;
        _borrowRecordRepository = borrowRecordRepository;
    }

    public User? ValidateUser(string username, string password)
    {
        return _userRepository.ValidateUser(username, password);
    }

    public User? GetById(int id)
    {
        return _userRepository.GetById(id);
    }

    public bool RegisterUser(User user)
    {
        return _userRepository.Add(user);
    }

    public bool UpdateUser(User user)
    {
        return _userRepository.Update(user);
    }

    public List<BorrowRecord> GetUserBooks(int userId)
    {
        return _borrowRecordRepository.GetActiveByUserId(userId);
    }

    public List<BorrowHistory> GetUserHistory(int userId)
    {
        return _borrowRecordRepository.GetHistoryByUserId(userId);
    }

    public List<User> GetAllUsers()
    {
        return _userRepository.GetAll();
    }
}

