using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs
{
    public class ChatRoomResponseDTO
    {
        public int Id { get; set; }
        public string UserId1 { get; set; }
        public string UserId2 { get; set; }
        public List<ChatMessageDTO> Messages { get; set; } = new();
        public List<ChatPictureDTO> Pictures { get; set; } = new();
    }
}
