using Azure.Core;
using Microsoft.EntityFrameworkCore;
using PaaPindenAPI.Data;
using Shared.Models;
using Shared.DTOs;
using Microsoft.AspNetCore.Http.HttpResults;

namespace PaaPindenAPI.Repositories
{
    public class ChatRepository : IChatRepository
    {

        private readonly PaaPindenContext _paaPindenContext;

        public ChatRepository(PaaPindenContext paaPindenContext)
        {
            _paaPindenContext = paaPindenContext;
        }

        public async Task CreateChatPicture(ChatPicture chatPicture, string loggedUserId)
        {
            if (chatPicture.UserId == null || chatPicture.Path == string.Empty || chatPicture.LinkChatRoomPicture.ChatId == 0)
                throw new ArgumentException();

            if (chatPicture.UserId != loggedUserId)
                throw new UnauthorizedAccessException();

            if ((await CheckChatRoomExistenceWithIdAndUserAsync(chatPicture.LinkChatRoomPicture.ChatId, chatPicture.UserId)) == false)
                throw new KeyNotFoundException();

            await _paaPindenContext.ChatPictures.AddAsync(chatPicture);
            await _paaPindenContext.SaveChangesAsync();
        }

        public async Task CreateChatRoomAsync(ChatRoom chatRoom, string loggedUserId)
        {
            if (chatRoom.UserId1 == string.Empty || chatRoom.UserId2 == string.Empty)
                throw new ArgumentException();

            if (chatRoom.UserId1 != loggedUserId && chatRoom.UserId2 != loggedUserId)
                throw new UnauthorizedAccessException();

            if (await CheckChatRoomExistenceWithUsersAsync(chatRoom.UserId1, chatRoom.UserId2))
                throw new ArgumentException();

            await _paaPindenContext.ChatRooms.AddAsync(chatRoom);
            await _paaPindenContext.SaveChangesAsync();
        }

        public async Task CreateMessageAsync(ChatMessage chatMessage, string loggedUserId)
        {
            if (chatMessage.UserId == null || chatMessage.Text == string.Empty || chatMessage.LinkChatRoomMessage.ChatId == 0)
                throw new ArgumentException();

            if (chatMessage.UserId != loggedUserId)
                throw new UnauthorizedAccessException();

            if ((await CheckChatRoomExistenceWithIdAndUserAsync(chatMessage.LinkChatRoomMessage.ChatId, chatMessage.UserId) == false))
                throw new KeyNotFoundException();

            await _paaPindenContext.ChatMessages.AddAsync(chatMessage);
            await _paaPindenContext.SaveChangesAsync();
        }

        public async Task DeleteMessageAsync(int chatmsgId, string loggedUserId)
        {
            if (chatmsgId == 0)
                throw new ArgumentException();

            var chatMessage = await _paaPindenContext.ChatMessages.FindAsync(chatmsgId);

            if (chatMessage == null)
                throw new KeyNotFoundException();

            if (chatMessage.UserId != loggedUserId)
                throw new UnauthorizedAccessException();

            _paaPindenContext.ChatMessages.Remove(chatMessage);
            await _paaPindenContext.SaveChangesAsync();

        }

        public async Task DeletePictureAsync(string path, string loggedUserId)
        {
            if (path == string.Empty || path == null)
                throw new ArgumentException();

            var chatPicture = await _paaPindenContext.ChatPictures.FindAsync(path);

            if (chatPicture == null)
                throw new KeyNotFoundException();

            if (chatPicture.UserId != loggedUserId)
                throw new UnauthorizedAccessException();

            _paaPindenContext.ChatPictures.Remove(chatPicture);
                await _paaPindenContext.SaveChangesAsync();
            
        }

        public async Task<ChatRoom> GetChatRoomAsync(string userId1, string userId2, string loggedUserId)
        {

            if (userId1 == null || userId2 == null)
                throw new ArgumentException();

            if (userId1 != loggedUserId && userId2 != loggedUserId)
                throw new UnauthorizedAccessException();

            var chatRoom = await _paaPindenContext.ChatRooms
                .Include(c => c.ChatMessages)
                   .ThenInclude(cm => cm.ChatMessage)
               .Include(c => c.ChatPictures)
                   .ThenInclude(cp => cp.ChatPicture)
               .FirstOrDefaultAsync(c => c.UserId1 == userId1 && c.UserId2 == userId2 || c.UserId1 == userId2 && c.UserId2 == userId1);

            if (chatRoom == null)
                throw new KeyNotFoundException();

            return chatRoom;
        }
        //Checks if a room exists between two users
        public async Task<bool> CheckChatRoomExistenceWithUsersAsync(string userId1, string userId2)
        {
            if (await _paaPindenContext.ChatRooms.AnyAsync(u => u.UserId1 == userId1 && u.UserId2 == userId2 || u.UserId2 == userId1 && u.UserId1 == userId2))
                return true;

            return false;
        }

        public async Task<bool> CheckChatRoomExistenceWithIdAndUserAsync(int id, string userId)
        {
            if (await _paaPindenContext.ChatRooms.AnyAsync(x => x.Id == id && (x.UserId1 == userId || x.UserId2 == userId)))
                return true;

            return false;
        }

    }
}
