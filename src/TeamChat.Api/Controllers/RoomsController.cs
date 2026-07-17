using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamChat.Api.Data;
using TeamChat.Api.Dtos;
using TeamChat.Api.Models;

namespace TeamChat.Api.Controllers;

[ApiController]
[Route("api/rooms")]
public class RoomsController : ControllerBase
{
    private readonly AppDbContext _db;

    public RoomsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ChatRoomDto>>> GetRooms()
    {
        var rooms = await _db.ChatRooms
            .OrderBy(r => r.CreatedAt)
            .Select(r => new ChatRoomDto(r.Id, r.Name, r.CreatedAt))
            .ToListAsync();

        return Ok(rooms);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ChatRoomDto>> GetRoom(int id)
    {
        var room = await _db.ChatRooms.FindAsync(id);
        if (room is null)
        {
            return NotFound(new { error = $"Chat room with id {id} was not found." });
        }

        return Ok(new ChatRoomDto(room.Id, room.Name, room.CreatedAt));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ChatRoomDto>> CreateRoom(CreateChatRoomRequest request)
    {
        var name = request.Name.Trim();
        if (name.Length == 0)
        {
            return BadRequest(new { error = "Room name must not be empty or whitespace." });
        }

        var exists = await _db.ChatRooms.AnyAsync(r => r.Name == name);
        if (exists)
        {
            return Conflict(new { error = $"Chat room '{name}' already exists." });
        }

        var room = new ChatRoom
        {
            Name = name,
            CreatedAt = DateTime.UtcNow
        };

        _db.ChatRooms.Add(room);
        await _db.SaveChangesAsync();

        var dto = new ChatRoomDto(room.Id, room.Name, room.CreatedAt);
        return CreatedAtAction(nameof(GetRoom), new { id = room.Id }, dto);
    }
}
