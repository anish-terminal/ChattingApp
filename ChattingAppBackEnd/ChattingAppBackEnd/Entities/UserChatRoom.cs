using System.ComponentModel.DataAnnotations.Schema;

namespace ChattingAppBackEnd.Entities
{
    public class UserChatRoom
    {
        public long UserChatRoomId { get; set; }
        public long UserId { get; set; }
        public long ChatRoomId { get; set; }
        public User User { get; set; }
        public ChatRoom ChatRoom { get; set; }
    }
}
