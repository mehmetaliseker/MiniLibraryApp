using MiniLibraryApp.Models;
using MiniLibraryApp.Repositories.Interfaces;

namespace MiniLibraryApp.Repositories;

public class UserRepository : IUserRepository
{
    private static List<User> _users = new()
    {
        new User
        {
            Id = 1,
            Username = "admin",
            Password = "admin",
            FullName = "Admin User",
            Email = "admin@library.com",
            Role = "Admin",
            CreatedAt = DateTime.Now
        },
        new User
        {
            Id = 2,
            Username = "testuser",
            Password = "test123",
            FullName = "Test User",
            Email = "test@example.com",
            Role = "User",
            CreatedAt = DateTime.Now
        }
    };
    private static int _nextId = 3;

    public User? GetById(int id)
    {
        return _users.FirstOrDefault(u => u.Id == id);
    }

    public User? GetByUsername(string username)
    {
        return _users.FirstOrDefault(u => u.Username == username);
    }

    public User? ValidateUser(string username, string password)
    {
        User? user = GetByUsername(username);
        if (user != null && user.Password == password)
        {
            return user;
        }
        return null;
    }

    public List<User> GetAll()
    {
        return _users.ToList();
    }

    public bool Add(User user)
    {
        if (GetByUsername(user.Username) != null)
        {
            return false;
        }

        user.Id = _nextId++;
        user.CreatedAt = DateTime.Now;
        _users.Add(user);
        return true;
    }

    public bool Update(User user)
    {
        User? existingUser = GetById(user.Id);
        if (existingUser == null)
        {
            return false;
        }

        existingUser.Username = user.Username;
        existingUser.Password = user.Password;
        existingUser.FullName = user.FullName;
        existingUser.Email = user.Email;
        existingUser.UpdatedAt = DateTime.Now;
        
        return true;
    }

    public bool Delete(int id)
    {
        User? user = GetById(id);
        if (user == null)
        {
            return false;
        }

        _users.Remove(user);
        return true;
    }
}

