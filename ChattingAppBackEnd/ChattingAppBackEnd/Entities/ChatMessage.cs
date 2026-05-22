namespace ChattingAppBackEnd.Entities
{
    public class ChatMessage
    {
        public long ChatMessageId { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public long UserId { get; set; }
        public long ChatRoomId { get; set; }
        public ChatRoom ChatRoom { get; set; }
        public User User { get; set; }
    }
}
