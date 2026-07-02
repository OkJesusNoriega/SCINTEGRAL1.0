using System.ComponentModel.DataAnnotations;

namespace SCINTEGRAL.ViewModels
{
    public class Catal1AViewModel
    {
        [Display(Name = "División")]
        public string Division { get; set; } = string.Empty;

        [Display(Name = "Zona")]
        public string Zona { get; set; } = string.Empty;

        [Display(Name = "Agencia")]
        public string Agencia { get; set; } = string.Empty;

        [Display(Name = "Población")]
        public string Poblacion { get; set; } = string.Empty;

        [Display(Name = "Ruta")]
        public string Ruta { get; set; } = string.Empty;

        [Display(Name = "Ciclo")]
        public string Ciclo { get; set; } = string.Empty;

        [Display(Name = "Año")]
        public int Anio { get; set; }

        [Display(Name = "Mes")]
        public short Mes { get; set; }

        [Display(Name = "Tipo")]
        public short Tipo { get; set; }

        [Display(Name = "Fecha Lectura")]
        public string? FechaLec { get; set; }

        [Display(Name = "Fecha Factura")]
        public string? FechaFact { get; set; }

        [Display(Name = "Fecha Reparto")]
        public string? FechaRep { get; set; }

        [Display(Name = "Fecha Vencimiento")]
        public string? FechaVenc { get; set; }

        [Display(Name = "Fecha Corte")]
        public string? FechaCor { get; set; }
    }
}
