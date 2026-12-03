using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PaaPindenAPI.Repositories;
using Shared.Models;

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
        public async Task<IActionResult> CreateChatRoomAsync(ChatRoom chatRoom)
        {
            if (chatRoom == null)
            {
                return BadRequest();
            }
            await _chatRepository.CreateChatRoomAsync(chatRoom);
            return Ok();
        }

        [HttpPost("/ChatMessage")]
        public async Task<IActionResult> CreateChatMessageAsync(ChatMessage chatMessage)
        {
            if (chatMessage == null)
            {
                return BadRequest();
            }
            await _chatRepository.CreateMessageAsync(chatMessage);
            return Ok();
        }
        [HttpPost("/ChatPicture")]
        public async Task<IActionResult> CreateChatPictureAsync(ChatPicture chatPicture)
        {
            if (chatPicture == null)
            {
                return BadRequest();
            }
            await _chatRepository.CreateChatPicture(chatPicture);
            return Ok();
        }
    }
}
