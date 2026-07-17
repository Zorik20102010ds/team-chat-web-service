namespace TeamChat.Api.Models;

public class ChatRoom
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}
