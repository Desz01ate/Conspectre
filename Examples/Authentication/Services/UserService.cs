using Example.Models;

namespace Example.Services;

public class UserService : IUserService
{
    private static readonly List<User> _users = new()
    {
        new User { Id = 1, Username = "john.doe", Email = "john.doe@example.com", FullName = "John Doe", Role = "User", CreatedAt = DateTime.Now.AddMonths(-6), LastLoginAt = DateTime.Now.AddDays(-1), IsActive = true },
        new User { Id = 2, Username = "jane.smith", Email = "jane.smith@example.com", FullName = "Jane Smith", Role = "Manager", CreatedAt = DateTime.Now.AddMonths(-8), LastLoginAt = DateTime.Now.AddDays(-3), IsActive = true },
        new User { Id = 3, Username = "bob.wilson", Email = "bob.wilson@example.com", FullName = "Bob Wilson", Role = "User", CreatedAt = DateTime.Now.AddMonths(-3), LastLoginAt = DateTime.Now.AddDays(-7), IsActive = false },
        new User { Id = 4, Username = "alice.brown", Email = "alice.brown@example.com", FullName = "Alice Brown", Role = "Admin", CreatedAt = DateTime.Now.AddMonths(-12), LastLoginAt = DateTime.Now.AddHours(-2), IsActive = true },
        new User { Id = 5, Username = "charlie.davis", Email = "charlie.davis@example.com", FullName = "Charlie Davis", Role = "User", CreatedAt = DateTime.Now.AddMonths(-2), LastLoginAt = DateTime.Now.AddDays(-5), IsActive = true }
    };

    public Task<List<User>> GetUsersAsync()
    {
        return Task.FromResult(_users);
    }

    public Task<User?> GetUserByIdAsync(int id)
    {
        var user = _users.FirstOrDefault(u => u.Id == id);
        return Task.FromResult(user);
    }
}