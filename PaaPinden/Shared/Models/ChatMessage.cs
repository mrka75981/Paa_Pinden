using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Numerics;
using System.Text;

namespace Shared.Models
{
    public class ChatMessage
    {
        public int Id { get; set; }
        public ChatRoom_Message LinkChatRoomMessage { get; set; }
        public string Text {get; set;}
        public DateTime Timestamp {get; set;}
        public string UserId {get; set;}
    }
}