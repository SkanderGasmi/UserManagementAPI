using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _users;

    public UsersController(IUserService users) => _users = users;

    [HttpGet]
    public ActionResult<IEnumerable<User>> GetAll() => Ok(_users.GetAll());

    [HttpGet("{id:int}")]
    public ActionResult<User> GetById(int id)
    {
        var user = _users.GetById(id);
        return user is null ? NotFound(new { message = $"User {id} was not found." }) : Ok(user);
    }

    [HttpPost]
    public ActionResult<User> Create(CreateUserRequest request)
    {
        if (_users.EmailExists(request.Email))
            return Conflict(new { message = "A user with this email address already exists." });

        var user = _users.Add(request);
        return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
    }

    [HttpPut("{id:int}")]
    public ActionResult<User> Update(int id, UpdateUserRequest request)
    {
        if (_users.GetById(id) is null)
            return NotFound(new { message = $"User {id} was not found." });

        if (_users.EmailExists(request.Email, id))
            return Conflict(new { message = "Another user already uses this email address." });

        var updated = _users.Update(id, request);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        return _users.Delete(id)
            ? NoContent()
            : NotFound(new { message = $"User {id} was not found." });
    }
}
