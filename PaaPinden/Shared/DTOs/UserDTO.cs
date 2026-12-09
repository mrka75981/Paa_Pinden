using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs
{
    public class UserDTO
    {
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? ProfilePictureName { get; set; }
    }
}
