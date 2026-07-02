using System;
using System.ComponentModel.DataAnnotations;

namespace SCINTEGRAL.ViewModels
{
    public class MailViewModel
    {
        [Display(Name = "RPU")]
        public string RPU { get; set; }

        [Display(Name = "Correo Principal")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        public string MAIL { get; set; }

        [Display(Name = "Correo Alterno 1")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        public string MAIL1 { get; set; }

        [Display(Name = "Correo Alterno 2")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        public string MAIL2 { get; set; }

        [Display(Name = "Teléfono Particular")]
        public string TELEFONO_PARTICULAR { get; set; }
    }
}