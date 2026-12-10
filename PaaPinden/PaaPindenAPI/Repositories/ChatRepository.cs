using Azure.Core;
using Microsoft.EntityFrameworkCore;
using PaaPindenAPI.Data;
using Shared.Models;
using Shared.DTOs;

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

        public async Task<ChatRoom> GetChatRoomAsync(string userId1, string userId2)
        {
            var chatRoom = await _paaPindenContext.ChatRooms
                .Include(c => c.ChatMessages)
                   .ThenInclude(cm => cm.ChatMessage)
               .Include(c => c.ChatPictures)
                   .ThenInclude(cp => cp.ChatPicture)
               .FirstOrDefaultAsync(c => c.UserId1 == userId1 && c.UserId2 == userId2);

            if (chatRoom == null)
                return null;

            return chatRoom;
        }

        public async Task<int> CheckChatRoomExistenceAsync(string userId1, string userId2)
        {
            var chatRoom = await _paaPindenContext.ChatRooms.FirstOrDefaultAsync(u => u.UserId1 == userId1 && u.UserId2 == userId2);
            if (chatRoom != null) return chatRoom.Id;
            return 0;
            
        }

    }
}
