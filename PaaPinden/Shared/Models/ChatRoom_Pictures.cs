using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Models
{
    public class ChatRoom_Pictures
    {
        public int ChatId { get; set; }
        public string Path { get; set; }
        public ChatRoom ChatRoom { get; set; } = null;
        public ChatPicture ChatPicture { get; set; } = null;
    }
}
