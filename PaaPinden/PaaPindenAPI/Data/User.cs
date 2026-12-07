using Microsoft.AspNetCore.Identity;
using Shared.Models;

namespace PaaPindenAPI.Data
{
    public class User : IdentityUser
    {

        public List<KnittingPost>? KnittingPosts { get; set; }
        public List<Comment>? Comments { get; set; }
        public List<Project>? Projects { get; set; }
        public List<ChatRoom>? ChatRooms { get; set; }
        public List<ChatMessage>? ChatMessages { get; set;}
        public List<ChatPicture>? ChatPictures { get; set; }

    }
}
