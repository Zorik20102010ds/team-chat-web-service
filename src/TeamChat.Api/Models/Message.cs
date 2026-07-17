namespace TeamChat.Api.Models;

public class Message
{
    public int Id { get; set; }

    public string Text { get; set; } = string.Empty;

    public DateTime SentAt { get; set; }

    public int UserId { get; set; }

    public User? User { get; set; }

    public int ChatRoomId { get; set; }

    public ChatRoom? ChatRoom { get; set; }
}
