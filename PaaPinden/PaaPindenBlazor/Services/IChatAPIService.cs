using Shared.DTOs;
using Shared.Models;

namespace PaaPindenBlazor.Services
{
    public interface IChatAPIService
    {
        Task CreateChatRoomAsync(ChatRoomDTO chatRoom);
        Task CreateMessageAsync(ChatMessageDTO chatMessage);
        Task CreatePictureAsync(ChatPictureDTO chatPicture);
        Task DeleteMessageAsync(int chatmsgId);
        Task DeletePictureAsync(string path);
        Task<List<ChatMessageDTO>> GetMessagesAsync(int chatroomid);
        Task<List<ChatPictureDTO>> GetPictureAsync(int chatroomid);
        Task<ChatRoomResponseDTO> GetChatRoomAsync(string sender, string reciever);
    }
}
