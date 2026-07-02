using System.ComponentModel.DataAnnotations;

namespace SCINTEGRAL.ViewModels
{
    public class Catal5ViewModel
    {
        [Display(Name = "RPU")]
        public string I5Rpu { get; set; } = string.Empty;

        [Display(Name = "Ciclo")]
        public string? I5Ciclo { get; set; }

        [Display(Name = "División")]
        public string? I5Division { get; set; }

        [Display(Name = "Zona")]
        public string? I5Zona { get; set; }

        [Display(Name = "Agencia")]
        public string? I5Agencia { get; set; }

        [Display(Name = "Población")]
        public string? I5Poblacion { get; set; }

        [Display(Name = "Ruta")]
        public string? I5Ruta { get; set; }

        [Display(Name = "Folio")]
        public string? I5Folio { get; set; }

        [Display(Name = "Estatus")]
        public short? I5Status { get; set; }

        [Display(Name = "Número de Cuenta")]
        public string NumCta
        {
            get
            {
                return $"{I5Ciclo ?? ""}" +
                       $"{I5Division ?? ""}" +
                       $"{I5Zona ?? ""}" +
                       $"{I5Agencia ?? ""}" +
                       $"{I5Poblacion ?? ""}" +
                       $"{I5Ruta ?? ""}" +
                       $"{I5Folio ?? ""}";
            }
        }
    }
    
}