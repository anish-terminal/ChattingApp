using ChattingAppBackEnd.DataBase;
using ChattingAppBackEnd.Entities;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ChattingAppBackEnd.Services
{
    public class ChattingService
    {
        private readonly ChattingDBContext _chattingDBContext;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ChattingService(ChattingDBContext chattingDBContext, IHttpContextAccessor httpContextAccessor)
        {
            _chattingDBContext = chattingDBContext;
            _httpContextAccessor = httpContextAccessor;
        }
        public List<ChatRoom> GetChatRoomList()
        {
            //var email = _context.Items["UserEmail"]?.ToString();
            var userId = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            List<UserChatRoom> userChatRoomList = _chattingDBContext.UserChatRoom.Where(x => x.User.UserId == long.Parse(userId)).ToList();

            List<ChatRoom> chatRooms = new List<ChatRoom>();

            foreach (UserChatRoom chatRoom in userChatRoomList)
            {
                chatRooms.Add(chatRoom.ChatRoom);
            }

            return chatRooms.ToList() ?? new List<ChatRoom>();
        }

        public List<ChatMessage> GetMessages(long ChatId)
        {
            return _chattingDBContext.ChatMessages.Where(x => x.ChatRoom.ChatRoomId == ChatId).ToList();
        }

        public async Task<ChatRoom> GetOrCreatePrivateChat(User Sender, User Receiver)
        {

            var existingChatRoomId = await _chattingDBContext.UserChatRoom
                                                .Where(x => x.UserId == Sender.UserId || x.UserId == Receiver.UserId)
                                                .GroupBy(u => u.ChatRoomId)
                                                .Where(g => g.Count() == 2)
                                                .Select(g => g.Key)
                                                .FirstOrDefaultAsync();

            if(existingChatRoomId != 0)
            {
                return await _chattingDBContext.ChatRoom.FirstAsync(x => x.ChatRoomId == existingChatRoomId);
            }

            ChatRoom chatRoom = new ChatRoom()
            {
                IsGroup = false,
                SenderEmail = Sender.Email,
                RecieverEmail = Receiver.Email
            };

            _chattingDBContext.ChatRoom.Add(chatRoom);
            await _chattingDBContext.SaveChangesAsync();

            var UserChatRoom = new List<UserChatRoom>()
            {
                new UserChatRoom
                {
                    UserId = Sender.UserId,
                    ChatRoomId = chatRoom.ChatRoomId
                },
                new UserChatRoom
                {
                    UserId = Receiver.UserId,
                    ChatRoomId= chatRoom.ChatRoomId
                }
            };

            _chattingDBContext.UserChatRoom.AddRange(UserChatRoom);
            await _chattingDBContext.SaveChangesAsync();

            return chatRoom;
            
        }

        public async Task SendMessage(string receiverEmail, string messageContent)
        {
            string userEmail = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.Email)?.Value;

            var sender = await _chattingDBContext.Users
                .SingleOrDefaultAsync(x => x.Email == userEmail);

            var receiver = await _chattingDBContext.Users
                .SingleOrDefaultAsync(x => x.Email == receiverEmail);

            if (sender == null || receiver == null)
                throw new Exception("User not found");

            var chatRoom = await GetOrCreatePrivateChat(sender, receiver);

            var message = new ChatMessage
            {
                Content = messageContent,
                UserId = sender.UserId,
                ChatRoomId = chatRoom.ChatRoomId,
                CreatedAt = DateTime.UtcNow
            };

            _chattingDBContext.ChatMessages.Add(message);
            await _chattingDBContext.SaveChangesAsync();
        }
    }
}
