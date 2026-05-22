using System.ComponentModel.DataAnnotations;

namespace ChattingAppBackEnd.Entities
{
    public class ChatRoom
    {
        public long ChatRoomId { get; set; }
        [Required]
        public bool IsGroup { get; set; }
        [Required]
        public string SenderEmail { get; set; }
        [Required]
        public string RecieverEmail { get; set; }

        public ICollection<UserChatRoom> UserChatRooms { get; set; }
        public ICollection<ChatMessage> Messages { get; set; }
    }
}
