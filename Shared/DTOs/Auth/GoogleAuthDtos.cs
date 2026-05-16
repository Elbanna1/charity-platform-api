using System.ComponentModel.DataAnnotations;

namespace Shared.DTOs.Auth
{
    public class GoogleLoginRequestDto
    {
        [Required]
        public string IdToken { get; set; } = string.Empty;
    }

    public class LinkGoogleRequestDto
    {
        [Required]
        public string IdToken { get; set; } = string.Empty;
    }
}
