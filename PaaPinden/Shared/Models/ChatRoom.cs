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
        public List<ChatMessage>? chatMessages{get; set;}
        public List<ChatPicture>? ChatPictures { get; set; }
    }
}
