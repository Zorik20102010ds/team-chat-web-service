using System.ComponentModel.DataAnnotations;

namespace TeamChat.Api.Dtos;

public record ChatRoomDto(int Id, string Name, DateTime CreatedAt);

public class CreateChatRoomRequest
{
    [Required(ErrorMessage = "Room name is required.")]
    [StringLength(80, MinimumLength = 1, ErrorMessage = "Room name must be between 1 and 80 characters.")]
    public string Name { get; set; } = string.Empty;
}
