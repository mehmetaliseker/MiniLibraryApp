using MiniLibraryApp.Models;

namespace MiniLibraryApp.Services.Interfaces;

public interface IUserService
{
    User? ValidateUser(string username, string password);
    User? GetById(int id);
    bool RegisterUser(User user);
    bool UpdateUser(User user);
    List<BorrowRecord> GetUserBooks(int userId);
    List<BorrowHistory> GetUserHistory(int userId);
    List<User> GetAllUsers();
}

