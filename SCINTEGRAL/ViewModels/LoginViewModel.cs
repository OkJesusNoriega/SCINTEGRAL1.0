//ViewModels/LoginViewModel.cs
using System.ComponentModel.DataAnnotations;

namespace SCINTEGRAL.ViewModels
{
    public class LoginViewModel
    {

        [Required(ErrorMessage = "El RPE o Correo es obligatorio.")]
        [Display(Name = "RPE o Correo Electrónico")]
        public string Credencial { get; set; } = string.Empty;
        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
        [Display(Name = "Recordarme")]
        public bool Recordarme { get; set; }

    }
}
