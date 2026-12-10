using Microsoft.AspNetCore.Identity;
using Shared.Models;

namespace Shared.Models
{
    public class User : IdentityUser
    {
        public List<KnittingPost>? KnittingPosts { get; set; }
        public List<Comment>? Comments { get; set; }
        public List<Project>? Projects { get; set; }
        public List<ChatRoom>? ChatRooms { get; set; }
        public List<ChatMessage>? ChatMessages { get; set;}
        public List<ChatPicture>? ChatPictures { get; set; }
        public string? ProfilePictureName { get; set; }
    }
}
