using Shared.Models;

namespace PaaPindenAPI.Repositories
{
    public interface IChatRepository
    {
        Task CreateChatRoomAsync(ChatRoom chatRoom);
        Task CreateMessageAsync(ChatMessage chatMessage);
        Task CreateChatPicture(ChatPicture chatPicture);
        Task DeleteMessageAsync(int chatmsgId);
        Task DeletePictureAsync(string path);
        Task<ChatRoom> GetChatRoomAsync(string userId1, string userId2);
        Task<int> CheckChatRoomExistenceAsync(string userId1, string userId2);
    }
}
