using System.ComponentModel.DataAnnotations;

namespace TeamChat.Api.Dtos;

public record UserDto(int Id, string Username, DateTime CreatedAt);

public class CreateUserRequest
{
    [Required(ErrorMessage = "Username is required.")]
    [StringLength(50, MinimumLength = 1, ErrorMessage = "Username must be between 1 and 50 characters.")]
    public string Username { get; set; } = string.Empty;
}
