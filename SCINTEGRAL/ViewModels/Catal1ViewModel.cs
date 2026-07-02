using System;
using System.ComponentModel.DataAnnotations;

namespace SCINTEGRAL.ViewModels
{
    public class Catal1ViewModel
    {
        [Display(Name = "División")]
        public string C1Division { get; set; } = string.Empty;

        [Display(Name = "Zona")]
        public string C1Zona { get; set; } = string.Empty;

        [Display(Name = "Agencia")]
        public string C1Agencia { get; set; } = string.Empty;

        [Display(Name = "Población")]
        public string C1Poblacion { get; set; } = string.Empty;

        [Display(Name = "Ruta")]
        public string C1Ruta { get; set; } = string.Empty;

        [Display(Name = "Ciclo")]
        public string C1Ciclo { get; set; } = string.Empty;

        [Display(Name = "Tipo Facturación")]
        public int? C1TipoFacturacion { get; set; }

        [Display(Name = "Estado")]
        public string? C1Edo { get; set; }

        [Display(Name = "Municipio")]
        public string? C1Mpio { get; set; }

        [Display(Name = "Capturado/Facturado")]
        public int? C1CapturadoFacturado { get; set; }

        [Display(Name = "Último Mes Facturado")]
        // Cambiamos DateTime? por DateOnly?
        public DateOnly? C1UltimoMesFacturado { get; set; }

    }
}
