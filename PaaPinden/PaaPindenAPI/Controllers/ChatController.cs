using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PaaPindenAPI.Repositories;
using Shared.DTOs;
using Shared.Models;

namespace PaaPindenAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly IChatRepository _chatRepository;
        private readonly UserManager<User> _userManager;
        private readonly string? loggedUserId;

        public ChatController(IChatRepository chatRepository, UserManager<User> userManager)
        {
            _chatRepository = chatRepository;
            _userManager = userManager;
            loggedUserId = _userManager.GetUserId(User);
        }

        [HttpPost]
        public async Task<IActionResult> CreateChatRoomAsync(ChatRoomDTO chatRoomDTO)
        {
            ChatRoom chatRoom = new ChatRoom()
            {
                UserId1 = chatRoomDTO.UserId1,
                UserId2 = chatRoomDTO.UserId2
            };
            await _chatRepository.CreateChatRoomAsync(chatRoom, loggedUserId);
            return Ok();
        }

        [HttpPost("/ChatMessage")]
        public async Task<IActionResult> CreateChatMessageAsync(ChatMessageDTO chatMessageDTO)
        {
            ChatMessage chatMessage = new()
            {
                Text = chatMessageDTO.Text,
                UserId = chatMessageDTO.UserId,
                Timestamp = chatMessageDTO.Timestamp
            };
            ChatRoom_Message chatRoom_Message = new()
            {
                ChatId = chatMessageDTO.ChatRoomId
            };
            chatMessage.LinkChatRoomMessage = chatRoom_Message;

            await _chatRepository.CreateMessageAsync(chatMessage, loggedUserId);
            return Ok();
        }
        [HttpPost("/ChatPicture")]
        public async Task<IActionResult> CreateChatPictureAsync(ChatPictureDTO chatPictureDTO)
        {

            ChatPicture chatPicture = new()
            {
                Path = chatPictureDTO.Path,
                UserId = chatPictureDTO.UserId,
                Timestamp = chatPictureDTO.Timestamp
            };
            ChatRoom_Pictures chatRoom_Pictures = new()
            {
                ChatId = chatPictureDTO.ChatRoomId,
                Path = chatPictureDTO.Path
            };
            chatPicture.LinkChatRoomPicture = chatRoom_Pictures;

            await _chatRepository.CreateChatPicture(chatPicture, loggedUserId);
            return Ok();
        }
        [HttpGet("{userId1}/{userId2}")]
        public async Task<IActionResult> GetChatRoomAsync(string userId1, string userId2)
        {
            var chatRoom = await _chatRepository.GetChatRoomAsync(userId1, userId2, loggedUserId);

            ChatRoomResponseDTO chatRoomDTO = new()
            {
                Id = chatRoom.Id,
                UserId1 = chatRoom.UserId1,
                UserId2 = chatRoom.UserId2,

                Messages = chatRoom.ChatMessages?.Select(link => new ChatMessageDTO
                {
                    Id = link.MessageId,
                    ChatRoomId = link.ChatId,
                    Text = link.ChatMessage.Text,
                    Timestamp = link.ChatMessage.Timestamp,
                    UserId = link.ChatMessage.UserId
                }).ToList() ?? new List<ChatMessageDTO>(),

                Pictures = chatRoom.ChatPictures?
                .Where(link => link.ChatPicture != null)
                .Select(link => new ChatPictureDTO
                {
                    ChatRoomId = link.ChatId,
                    Path = link.ChatPicture.Path,
                    Timestamp = link.ChatPicture.Timestamp,
                    UserId = link.ChatPicture.UserId
                })
                .ToList() ?? new List<ChatPictureDTO>()
            };

            return Ok(chatRoomDTO);
        }
        [HttpDelete("/Message/{chatMsgId}")]
        public async Task<IActionResult> DeleteMessageAsync(int chatMsgId)
        {
            await _chatRepository.DeleteMessageAsync(chatMsgId, loggedUserId);
            return Ok();
        }
        [HttpDelete("/Picture/{path}")]
        public async Task<IActionResult> DeleteMessageAsync(string path)
        {
            await _chatRepository.DeletePictureAsync(path, loggedUserId);
            return Ok();
        }
    }
}
