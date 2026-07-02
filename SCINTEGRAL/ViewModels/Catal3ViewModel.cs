using System.ComponentModel.DataAnnotations;

namespace SCINTEGRAL.ViewModels
{
    public class Catal3ViewModel
    {
        [Display(Name = "Número Medidor")]
        public string I3Numed { get; set; } = string.Empty;

        [Display(Name = "Cve Medidor")]
        public string I3Cvmed { get; set; } = string.Empty;

        [Display(Name = "Estatus")]
        public string I3Status { get; set; } = string.Empty;

        [Display(Name = "RPU")]
        public string I3Rpu { get; set; } = string.Empty;

        [Display(Name = "Código Medidor")]
        public string? I3CodigoMed { get; set; }

        [Display(Name = "Código Lote")]
        public string? I3CodigoLot { get; set; }

        [Display(Name = "Carátulas")]
        public int? I3Caratulas { get; set; }

        [Display(Name = "Multiplicador")]
        public int? I3Multiplicador { get; set; }

        [Display(Name = "Clave Proceso")]
        public int? I3ClaveProceso { get; set; }

        [Display(Name = "Sello Medidor")]
        public string? I3SelloMed { get; set; }
    }
}
