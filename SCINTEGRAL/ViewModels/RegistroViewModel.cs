// ViewModels/RegistroViewModel.cs

using System.ComponentModel.DataAnnotations;

namespace SCINTEGRAL.ViewModels
{
    public class RegistroViewModel
    {
        [Required(ErrorMessage = "El RPE es obligatorio.")]
        [StringLength(12, MinimumLength = 3, ErrorMessage = "El RPE debe tener entre 3 y 12 caracteres.")]
        [RegularExpression("^[a-zA-Z0-9]+$", ErrorMessage = "El RPE solo permite letras y números.")]
        public string Rpe { get; set; } = string.Empty;
        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "El formato del correo no es válido.")]
        [StringLength(256)]
        public string Email { get; set; } = string.Empty;
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(256)]
        public string Nombre { get; set; } = string.Empty;
        [Required(ErrorMessage = "El apellido paterno es obligatorio.")]
        [Display(Name = "Apellido Paterno")]
        [StringLength(256)]
        public string ApellidoPaterno { get; set; } = string.Empty;
        [Required(ErrorMessage = "El apellido materno es obligatorio.")]
        [Display(Name = "Apellido Materno")]
        [StringLength(256)]
        public string ApellidoMaterno { get; set; } = string.Empty;
        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres.")]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Confirmar Contraseña")]
        [Compare("Password", ErrorMessage = "Las contraseñas no coinciden.")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Display(Name = "Administrador o Empleado" )]
        [Required(ErrorMessage = "El rol es obligatorio.")]
        public string Rol { get; set; } = "Empleado";

        [Display(Name = " El usuario esta activo o inactivo? " )]
        public bool Activo { get; set; } = true;
    }
}
