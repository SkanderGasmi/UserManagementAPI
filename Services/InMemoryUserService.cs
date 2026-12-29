using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

// Demo storage: data resets whenever the application restarts.
// Replace this service with Entity Framework Core and a database for production.
public class InMemoryUserService : IUserService
{
    private readonly List<User> _users =
    [
        new User { Id = 1, Name = "Alex Morgan", Email = "alex@example.com", Age = 28 },
        new User { Id = 2, Name = "Taylor Smith", Email = "taylor@example.com", Age = 32 }
    ];

    private int _nextId = 3;
    private readonly object _lock = new();

    public IReadOnlyCollection<User> GetAll()
    {
        lock (_lock) return _users.Select(Clone).ToList();
    }

    public User? GetById(int id)
    {
        lock (_lock)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            return user is null ? null : Clone(user);
        }
    }

    public User Add(CreateUserRequest request)
    {
        lock (_lock)
        {
            var user = new User
            {
                Id = _nextId++,
                Name = request.Name.Trim(),
                Email = request.Email.Trim().ToLowerInvariant(),
                Age = request.Age
            };
            _users.Add(user);
            return Clone(user);
        }
    }

    public User? Update(int id, UpdateUserRequest request)
    {
        lock (_lock)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user is null) return null;

            user.Name = request.Name.Trim();
            user.Email = request.Email.Trim().ToLowerInvariant();
            user.Age = request.Age;
            return Clone(user);
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            return user is not null && _users.Remove(user);
        }
    }

    public bool EmailExists(string email, int? excludingUserId = null)
    {
        var normalized = email.Trim();
        lock (_lock)
        {
            return _users.Any(u =>
                u.Email.Equals(normalized, StringComparison.OrdinalIgnoreCase)
                && u.Id != excludingUserId);
        }
    }

    private static User Clone(User user) => new()
    {
        Id = user.Id,
        Name = user.Name,
        Email = user.Email,
        Age = user.Age
    };
}
