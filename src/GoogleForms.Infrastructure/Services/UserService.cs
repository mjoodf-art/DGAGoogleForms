using GoogleForms.Core.Enums;
using GoogleForms.Core.Interfaces;
using GoogleForms.Core.Models;
using GoogleForms.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GoogleForms.Infrastructure.Services;

public class UserService : IUserService
{
    private readonly ApplicationDbContext _db;
    public UserService(ApplicationDbContext db) => _db = db;

    public async Task<List<User>> GetAllUsersAsync() =>
        await _db.Users.AsNoTracking().OrderBy(u => u.Username).ToListAsync();

    public async Task<User?> GetUserByIdAsync(int id) =>
        await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);

    public async Task<User?> GetUserByUsernameAsync(string username) =>
        await _db.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username == username);

    public async Task<User> CreateUserAsync(string username, string email, UserType type)
    {
        var user = new User
        {
            Username  = username,
            Email     = email,
            Type      = type,
            IsActive  = true,
            CreatedAt = DateTime.UtcNow
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        var u = await _db.Users.FindAsync(id);
        if (u == null) return false;
        _db.Users.Remove(u);
        await _db.SaveChangesAsync();
        return true;
    }
}
