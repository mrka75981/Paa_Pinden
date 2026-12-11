using System.ComponentModel.DataAnnotations;

namespace PaaPindenBlazor.DTOs
{
    public class UserFormDTO
    {
        [Required(ErrorMessage = "Brugernavn skal udfyldes.")]
        public string? UserName { get; set; }
        [Required(ErrorMessage = "Email skal udfyldes.")]
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? ProfilePictureName { get; set; }
        public IFormFile? ProfilePicture { get; set; }
    }
}
