using System.ComponentModel.DataAnnotations;

namespace net_api.Controllers.auth.dto
{
    public class ChangePasswordDto
    {
        [Required(ErrorMessage = "La contraseña actual es obligatoria.")]
        public required string ContrasenaActual { get; set; }

        [Required(ErrorMessage = "La nueva contraseña es obligatoria.")]
        [MinLength(6, ErrorMessage = "La nueva contraseña debe tener al menos 6 caracteres.")]
        public required string ContrasenaNueva { get; set; }

        [Required(ErrorMessage = "La confirmación de la contraseña es obligatoria.")]
        [Compare(nameof(ContrasenaNueva), ErrorMessage = "La confirmación de la contraseña no coincide con la nueva contraseña.")]
        public required string ConfirmarContrasena { get; set; }
    }
}
