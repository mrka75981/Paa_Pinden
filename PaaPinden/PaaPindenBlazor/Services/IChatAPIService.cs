using Shared.Models;

namespace PaaPindenBlazor.Services
{
    public interface IChatAPIService
    {
        Task CreateChatRoomAsync(ChatRoom chatRoom);
        Task CreateMessageAsync(ChatMessage chatMessage);
        Task CreatePictureAsync(ChatPicture chatPicture);
        Task DeleteMessageAsync(int chatmsgId);
        Task DeletePictureAsync(string path);
        Task<List<ChatMessage>> GetMessagesAsync(int chatroomid);
        Task<List<ChatPicture>> GetPictureAsync(int chatroomid);
        Task<ChatRoom> GetChatRoomAsync(string sender, string reciever);
    }
}
