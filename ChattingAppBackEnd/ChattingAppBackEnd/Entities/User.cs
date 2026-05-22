using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Xml;

namespace ChattingAppBackEnd.Entities
{
    [Index(nameof(Email), IsUnique = true)]
    [Index(nameof(OTP), IsUnique = true)]
    public class User
    {
        [Key]
        public long UserId { get; set; }
        [Required]
        public string Email { get; set; }
        public string FullName { get; set; }
        public string OTP { get; set; }

        public ICollection<UserChatRoom> UserChatRooms { get; set; }
        public ICollection<ChatMessage> Messages { get; set; }
    }
}
