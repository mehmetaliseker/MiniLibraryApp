using MiniLibraryApp.Models;

namespace MiniLibraryApp.Repositories.Interfaces;

public interface IUserRepository
{
    User? GetById(int id);
    User? GetByUsername(string username);
    User? ValidateUser(string username, string password);
    List<User> GetAll();
    bool Add(User user);
    bool Update(User user);
    bool Delete(int id);
}

