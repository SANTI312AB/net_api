using System.ComponentModel.DataAnnotations;

namespace net_api.Controllers.auth.dto
{
    public class RefreshTokenRequestDto
    {
        [Required(ErrorMessage = "El token de refresco es obligatorio.")]
        public required string RefreshToken { get; set; }
    }
}
