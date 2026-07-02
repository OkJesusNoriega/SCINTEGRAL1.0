using System;
using System.ComponentModel.DataAnnotations;

namespace SCINTEGRAL.ViewModels
{
    public class Catal4ViewModel
    {
        [Display(Name = "RPU")]
        public string I4Rpu { get; set; } = string.Empty;

        [Display(Name = "Fecha Adeudo")]
        [DataType(DataType.Date)]
        public DateTime I4FechaAde { get; set; }

        [Display(Name = "Tipo Adeudo")]
        public int I4TipoAde { get; set; }

        [Display(Name = "Dígito")]
        public short I4Digito { get; set; }

        [Display(Name = "Consumo Desde")]
        [DataType(DataType.Date)]
        public DateTime? I4PeriodoConsumoDesde { get; set; }

        [Display(Name = "Consumo Hasta")]
        [DataType(DataType.Date)]
        public DateTime? I4PeriodoConsumoHasta { get; set; }

        [Display(Name = "kWh")]
        public string? I4Kwh { get; set; }

        [Display(Name = "Energía")]
        public double? I4Energia { get; set; }

        [Display(Name = "IVA")]
        public double? I4Iva { get; set; }

        [Display(Name = "DAP")]
        public double? I4Dap { get; set; }

        [Display(Name = "Tarifa Fac.")]
        public int? I4TarifaFac { get; set; }

        [Display(Name = "Dif. Más")]
        public double? I4DifMas { get; set; }

        [Display(Name = "Dif. Menos")]
        public double? I4DifMenos { get; set; }

        [Display(Name = "Cve. Facturación")]
        public string? I4CveFact { get; set; }

        [Display(Name = "Total")]
        public double? I4Total { get; set; }

        [Display(Name = "Estatus")]
        public int? I4Sts { get; set; }

        [Display(Name = "Fecha Operación")]
        [DataType(DataType.Date)]
        public DateTime? I4FechaOperacion { get; set; }

        [Display(Name = "Clave Operación")]
        public int? I4ClaveOperacion { get; set; }

        [Display(Name = "Clave Operador")]
        public string? I4ClaveOperador { get; set; }
    }
}
