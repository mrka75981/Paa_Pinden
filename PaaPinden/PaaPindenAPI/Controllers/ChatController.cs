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
            int chatRoomId = await _chatRepository.CheckChatRoomExistenceAsync(chatRoomDTO.UserId1, chatRoomDTO.UserId2);
            if (chatRoomId != 0)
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


            await _chatRepository.CreateChatPicture(chatPicture);
            return Ok();
        }
        [HttpGet("{userId1}/{userId2}")]
        public async Task<IActionResult> GetChatRoomAsync(string userId1, string userId2)
        {
            if (userId1 == null || userId2 == null)
            {
                return BadRequest();
            }
            var chatRoom = await _chatRepository.GetChatRoomAsync(userId1, userId2);
            if (chatRoom == null)
            {
                return BadRequest();
            }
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
            if (chatMsgId <= 0)
                return null;

            await _chatRepository.DeleteMessageAsync(chatMsgId);
            return Ok();
        }
        [HttpDelete("/Picture/{path}")]
        public async Task<IActionResult> DeleteMessageAsync(string path)
        {
            if (path == null)
                return null;

            await _chatRepository.DeletePictureAsync(path);
            return Ok();
        }
    }
}
