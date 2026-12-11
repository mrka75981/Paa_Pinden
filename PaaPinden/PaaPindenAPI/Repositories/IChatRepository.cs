using Shared.Models;

namespace PaaPindenAPI.Repositories
{
    public interface IChatRepository
    {
        Task CreateChatRoomAsync(ChatRoom chatRoom, string loggedUserId);
        Task CreateMessageAsync(ChatMessage chatMessage, string loggedUserId);
        Task CreateChatPicture(ChatPicture chatPicture, string loggedUserId);
        Task DeleteMessageAsync(int chatmsgId, string loggedUserId);
        Task DeletePictureAsync(string path, string loggedUserId);
        Task<ChatRoom> GetChatRoomAsync(string userId1, string userId2, string loggedUserId);
        Task<bool> CheckChatRoomExistenceWithUsersAsync(string userId1, string userId2);
        Task<bool> CheckChatRoomExistenceWithIdAndUserAsync(int id, string userId);
    }
}
