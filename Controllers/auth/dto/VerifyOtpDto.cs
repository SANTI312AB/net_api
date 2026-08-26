using System.ComponentModel.DataAnnotations;

namespace net_api.Controllers.auth.dto
{
    public class VerifyOtpDto
    {
        [Required(ErrorMessage = "El código OTP es obligatorio.")]
        public required string OtpCode { get; set; }
    }
}