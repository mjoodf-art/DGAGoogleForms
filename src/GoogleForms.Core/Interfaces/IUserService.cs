using GoogleForms.Core.Models;
using GoogleForms.Core.Enums;

namespace GoogleForms.Core.Interfaces;

public interface IUserService
{
    Task<List<User>> GetAllUsersAsync();
    Task<User?> GetUserByIdAsync(int id);
    Task<User?> GetUserByUsernameAsync(string username);
    Task<User> CreateUserAsync(string username, string email, UserType type);
    Task<bool> DeleteUserAsync(int id);
}
