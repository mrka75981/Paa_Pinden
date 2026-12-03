using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PaaPindenAPI.Repositories;
using Shared.Models;
using Shared.DTOs;

namespace PaaPindenAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly IChatRepository _chatRepository;

        public ChatController(IChatRepository chatRepository)
        {
            _chatRepository = chatRepository;
        }

        [HttpPost]
        public async Task<IActionResult> CreateChatRoomAsync(ChatRoomDTO chatRoomDTO)
        {
            if (chatRoomDTO == null)
            {
                return BadRequest();
            }

            ChatRoom chatRoom = new ChatRoom()
            {
                UserId1 = chatRoomDTO.UserId1,
                UserId2 = chatRoomDTO.UserId2
            };
            await _chatRepository.CreateChatRoomAsync(chatRoom);
            return Ok();
        }

        [HttpPost("/ChatMessage")]
        public async Task<IActionResult> CreateChatMessageAsync(ChatMessageDTO chatMessageDTO)
        {
            if (chatMessageDTO == null)
            {
                return BadRequest();
            }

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

            await _chatRepository.CreateMessageAsync(chatMessage);
            return Ok();
        }
        [HttpPost("/ChatPicture")]
        public async Task<IActionResult> CreateChatPictureAsync(ChatPictureDTO chatPictureDTO)
        {
            if (chatPictureDTO == null)
            {
                return BadRequest();
            }

            ChatPicture chatPicture  = new()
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


            await _chatRepository.CreateChatPicture(chatPicture);
            return Ok();
        }
    }
}
