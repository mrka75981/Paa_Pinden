using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Models
{
    public class ChatRoom
    {
        public int Id{ get; set; }
        public string UserId1 { get; set; }
        public string UserId2 { get; set; }
        public List<ChatRoom_Message>? ChatMessages { get; set; } = null;
        public List<ChatRoom_Pictures>? ChatPictures { get; set; } = null;
    }
}
