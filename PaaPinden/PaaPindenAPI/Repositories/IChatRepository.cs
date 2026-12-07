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
        Task<ChatRoom> GetChatRoomAsync(int chatRoomId);

     //   Task<List<ChatMessage>> GetMessagesAsync(int chatroomid);
     //   Task<List<ChatPicture>> GetPicturesAsync(int chatroomid);
    }
}
