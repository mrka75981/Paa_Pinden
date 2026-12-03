using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Models
{
    public class ChatPicture
    {
        public string Path { get; set; }
        public ChatRoom_Pictures LinkChatRoomPicture{ get; set; }
        public DateTime Timestamp { get; set; }
        public string UserId { get; set; }
    }
}
