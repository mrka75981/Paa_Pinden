using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Models
{
    public class ChatPicture
    {
        public int Id { get; set; }
        public int ChatId { get; set; }
        public string Path { get; set; }
        public DateTime Timestamp { get; set; }
        public string UserId { get; set; }
    }
}
}
