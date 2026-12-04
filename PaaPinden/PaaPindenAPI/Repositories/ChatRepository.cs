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

        // public async Task<List<ChatMessage>> GetMessagesAsync(int chatRoomId)
        // {
        //     var chatRoom = await _paaPindenContext.ChatRooms.FindAsync(chatRoomId);
        //     if (chatRoom != null)
        //     {
        //         var chatMessageLinks = chatRoom.ChatMessages;
        //         if (chatMessageLinks != null)
        //         {
        //             var chatMessage = chatMessageLinks.Where(c => c.ChatId == chatRoomId).Select(c => c.ChatMessage).ToList();
        //             return chatMessage;
        //         }
        //     }
        //     return null; 
        // }
        // 
        // public async Task<List<ChatPicture>> GetPicturesAsync(int chatRoomId)
        // {
        //     var chatRoom = await _paaPindenContext.ChatRooms.FindAsync(chatRoomId);
        //     if (chatRoom != null)
        //     {
        //         var chatPictureLinks = chatRoom.ChatPictures;
        //         if (chatPictureLinks != null)
        //         {
        //             var chatPicture = chatPictureLinks.Where(c => c.ChatId == chatRoomId).Select(c => c.ChatPicture).ToList();
        //
        //             return chatPicture;
        //         }
        //     }
        //     return null;
        // }

        public async Task<ChatRoom> GetChatRoomAsync(int chatRoomId)
        {
            var chatRoom = await _paaPindenContext.ChatRooms
                .Include(c => c.ChatMessages)
                   .ThenInclude(cm => cm.ChatMessage)
               .Include(c => c.ChatPictures)
                   .ThenInclude(cp => cp.ChatPicture)
               .FirstOrDefaultAsync(c => c.Id == chatRoomId);

            if (chatRoom == null)
                return null;

            return chatRoom;
        }
    }
}
