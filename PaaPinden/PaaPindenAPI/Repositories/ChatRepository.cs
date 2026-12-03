using PaaPindenAPI.Data;
using Shared.Models;

namespace PaaPindenAPI.Repositories
{
    public class ChatRepository : IChatRepository
    {

        private readonly PaaPindenContext _paaPindenContext;

        public ChatRepository(PaaPindenContext paaPindenContext)
        {
            _paaPindenContext = paaPindenContext;
        }

        public async Task CreateChatPicture(ChatPicture chatPicture)
        {
            await _paaPindenContext.ChatPictures.AddAsync(chatPicture);
            await _paaPindenContext.SaveChangesAsync();
        }

        public async Task CreateChatRoomAsync(ChatRoom chatRoom)
        {
            await _paaPindenContext.ChatRooms.AddAsync(chatRoom);
            await _paaPindenContext.SaveChangesAsync();
        }

        public async Task CreateMessageAsync(ChatMessage chatMessage)
        {
            await _paaPindenContext.ChatMessages.AddAsync(chatMessage);
            await _paaPindenContext.SaveChangesAsync();
        }

        public async Task DeleteMessageAsync(int chatmsgId)
        {
            var chatMessage = await _paaPindenContext.ChatMessages.FindAsync(chatmsgId);
            if (chatMessage != null)
            {
                _paaPindenContext.ChatMessages.Remove(chatMessage);
                await _paaPindenContext.SaveChangesAsync();
            }
        }

        public async Task DeletePictureAsync(string path)
        {
            var chatPicture = await _paaPindenContext.ChatPictures.FindAsync(path);
            if (chatPicture != null)
            {
                _paaPindenContext.ChatPictures.Remove(chatPicture);
                await _paaPindenContext.SaveChangesAsync();
            }
        }

        public async Task<List<ChatMessage>> GetMessagesAsync(int chatroomid)
        {
            var chatRoom = await _paaPindenContext.Chat_RoomMessage.FindAsync(chatroomid);
            if (chatRoom != null)
            {
                var chatMessages = chatRoom.ChatMessage;
                if (chatMessages != null)
                {
                    return null;
                }
            }
            return null; 
        }
        
        public async Task<List<ChatPicture>> GetPicturesAsync(int chatroomid)
        {
            var chatRoom = await _paaPindenContext.Chat_RoomPicture.FindAsync(chatroomid);
            if (chatRoom != null)
            {
                var chatPictures = chatRoom.ChatPicture;
                if (chatPictures != null)
                {
                    return null;
                }
            }
            return null;
        }
    }
}
