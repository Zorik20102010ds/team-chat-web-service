using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamChat.Api.Data;
using TeamChat.Api.Dtos;
using TeamChat.Api.Models;

namespace TeamChat.Api.Controllers;

[ApiController]
[Route("api/rooms/{roomId:int}/messages")]
public class MessagesController : ControllerBase
{
    private readonly AppDbContext _db;

    public MessagesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<MessageDto>>> GetMessages(int roomId)
    {
        var roomExists = await _db.ChatRooms.AnyAsync(r => r.Id == roomId);
        if (!roomExists)
        {
            return NotFound(new { error = $"Chat room with id {roomId} was not found." });
        }

        var messages = await _db.Messages
            .Where(m => m.ChatRoomId == roomId)
            .OrderBy(m => m.SentAt)
            .ThenBy(m => m.Id)
            .Select(m => new MessageDto(
                m.Id,
                m.Text,
                m.SentAt,
                m.UserId,
                m.User!.Username,
                m.ChatRoomId))
            .ToListAsync();

        return Ok(messages);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MessageDto>> SendMessage(int roomId, CreateMessageRequest request)
    {
        var room = await _db.ChatRooms.FindAsync(roomId);
        if (room is null)
        {
            return NotFound(new { error = $"Chat room with id {roomId} was not found." });
        }

        var user = await _db.Users.FindAsync(request.UserId);
        if (user is null)
        {
            return NotFound(new { error = $"User with id {request.UserId} was not found." });
        }

        var text = request.Text.Trim();
        if (text.Length == 0)
        {
            return BadRequest(new { error = "Message text must not be empty or whitespace." });
        }

        var message = new Message
        {
            Text = text,
            SentAt = DateTime.UtcNow,
            UserId = user.Id,
            ChatRoomId = room.Id
        };

        _db.Messages.Add(message);
        await _db.SaveChangesAsync();

        var dto = new MessageDto(
            message.Id,
            message.Text,
            message.SentAt,
            message.UserId,
            user.Username,
            message.ChatRoomId);

        return CreatedAtAction(nameof(GetMessages), new { roomId = room.Id }, dto);
    }
}
