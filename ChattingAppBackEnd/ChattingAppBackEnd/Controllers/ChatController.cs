using ChattingAppBackEnd.Entities;
using ChattingAppBackEnd.RequestDTO;
using ChattingAppBackEnd.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ChattingAppBackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ChatController : ControllerBase
    {
         private readonly ChattingService _chattingService;
        public ChatController(ChattingService chattingService)
        {
            _chattingService = chattingService;
        }

        [HttpGet("chatlist")]
        public ActionResult<List<ChatRoom>> GetChatList()
        {
            try
            {
                var chatrooms = _chattingService.GetChatRoomList();

                return Ok(chatrooms ?? new List<ChatRoom>());
            }
            catch
            {
                return StatusCode(500, "Error while fetching chat list");
            }
        }

        [HttpGet("getmessages/{chatId}")]
        public List<ChatMessage> GetMessages(long chatId)
        {
            try
            {
                List<ChatMessage> chatMessages = _chattingService.GetMessages(chatId).ToList();
                return chatMessages;
            }
            catch (Exception ex)
            {
                throw new Exception("Error while fetching Messages", ex);
            }
        }

        [HttpPost("sendmessage")]
        public async Task SendMessage([FromBody] sendMessage sendMessage)
        {
            try
            {
                await _chattingService.SendMessage(sendMessage.receiverEmail, sendMessage.message);
            }
            catch (Exception ex)
            {
                throw new Exception("Error while Sending Message", ex);
            }
        }
    }
}
