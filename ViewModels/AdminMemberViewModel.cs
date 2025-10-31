using MiniLibraryApp.Models;
using MiniLibraryApp.Services.Interfaces;

namespace MiniLibraryApp.ViewModels;

public class AdminMemberViewModel
{
    private readonly IUserService _userService;

    public AdminMemberViewModel(IUserService userService)
    {
        _userService = userService;
    }

    public List<User> GetAllMembers()
    {
        return _userService.GetAllUsers();
    }

    public List<User> SearchMembers(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return GetAllMembers();
        }
        
        return GetAllMembers()
            .Where(u => u.FullName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                       u.Username.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                       u.Email.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}

