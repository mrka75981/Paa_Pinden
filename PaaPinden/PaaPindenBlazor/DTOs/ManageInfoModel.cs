using System.ComponentModel.DataAnnotations;

namespace PaaPindenBlazor.DTOs
{
    public class ManageInfoModel
    {
        [Required(ErrorMessage = "E-mail skal udfyldes.")]
        [EmailAddress(ErrorMessage = "Ugyldig e-mailadresse.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ny adgangskode skal udfyldes.")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nuværende adgangskode skal udfyldes.")]
        public string OldPassword { get; set; } = string.Empty;
    }
}
