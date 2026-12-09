using Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs
{
    public class ChatMessageDTO
    {
        public int Id { get; set; }
        public int ChatRoomId { get; set; }
        public string Text { get; set; }
        public DateTime Timestamp { get; set; }
        public string UserId { get; set; }
    }
}
