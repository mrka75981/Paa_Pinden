using Shared.Models;

namespace PaaPindenBlazor.Services
{
    public interface IChatAPIService
    {
        Task CreateChatRoomAsync(ChatRoom chatRoom);
        Task CreateMessageAsync(ChatMessage chatMessage);

        Task DeleteMessageAsync(int chatmsgId);

        Task DeletePictureAsync(string path);

        Task<List<ChatMessage>> GetMessagesAsync(int chatroomid);
 




    }
}
