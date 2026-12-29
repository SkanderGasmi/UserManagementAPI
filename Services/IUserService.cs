using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public interface IUserService
{
    IReadOnlyCollection<User> GetAll();
    User? GetById(int id);
    User Add(CreateUserRequest request);
    User? Update(int id, UpdateUserRequest request);
    bool Delete(int id);
    bool EmailExists(string email, int? excludingUserId = null);
}
