using System.ComponentModel.DataAnnotations;

namespace TeamChat.Api.Dtos;

public record MessageDto(
    int Id,
    string Text,
    DateTime SentAt,
    int UserId,
    string Username,
    int ChatRoomId);

public class CreateMessageRequest
{
    [Required(ErrorMessage = "UserId is required.")]
    public int UserId { get; set; }

    [Required(ErrorMessage = "Message text is required.")]
    [StringLength(1000, MinimumLength = 1, ErrorMessage = "Message text must be between 1 and 1000 characters.")]
    public string Text { get; set; } = string.Empty;
}
