using MiniLibraryApp.Models;
using MiniLibraryApp.Services.Interfaces;

namespace MiniLibraryApp.ViewModels;

public class ProfileViewModel
{
    private readonly IUserService _userService;
    public int CurrentUserId { get; set; }

    public ProfileViewModel(IUserService userService)
    {
        _userService = userService;
    }

    public User? GetCurrentUser()
    {
        return _userService.GetById(CurrentUserId);
    }

    public bool UpdateProfile(User user)
    {
        return _userService.UpdateUser(user);
    }

    public List<BorrowHistory> GetUserHistory()
    {
        return _userService.GetUserHistory(CurrentUserId);
    }
}

