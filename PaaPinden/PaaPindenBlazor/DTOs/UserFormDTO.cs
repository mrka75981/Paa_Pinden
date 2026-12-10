namespace PaaPindenBlazor.DTOs
{
    public class UserFormDTO
    {
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? ProfilePictureName { get; set; }
        public IFormFile? ProfilePicture { get; set; }
    }
}
