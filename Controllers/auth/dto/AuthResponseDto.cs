namespace net_api.Controllers.auth.dto
{
    public class AuthResponseDto
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime Expiracion { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
