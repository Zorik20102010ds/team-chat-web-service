using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamChat.Api.Data;
using TeamChat.Api.Dtos;
using TeamChat.Api.Models;

namespace TeamChat.Api.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;

    public UsersController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers()
    {
        var users = await _db.Users
            .OrderBy(u => u.CreatedAt)
            .Select(u => new UserDto(u.Id, u.Username, u.CreatedAt))
            .ToListAsync();

        return Ok(users);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> GetUser(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null)
        {
            return NotFound(new { error = $"User with id {id} was not found." });
        }

        return Ok(new UserDto(user.Id, user.Username, user.CreatedAt));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserDto>> CreateUser(CreateUserRequest request)
    {
        var username = request.Username.Trim();
        if (username.Length == 0)
        {
            return BadRequest(new { error = "Username must not be empty or whitespace." });
        }

        var exists = await _db.Users.AnyAsync(u => u.Username == username);
        if (exists)
        {
            return Conflict(new { error = $"User '{username}' already exists." });
        }

        var user = new User
        {
            Username = username,
            CreatedAt = DateTime.UtcNow
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        var dto = new UserDto(user.Id, user.Username, user.CreatedAt);
        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, dto);
    }
}
