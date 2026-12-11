using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Models
{
    public class ChatRoom_Message
    {
        public int ChatId { get; set; }
        public int  MessageId{ get; set; }

        public ChatRoom ChatRoom { get; set; } = null;
        public ChatMessage ChatMessage { get; set; } = null;
    }
}
