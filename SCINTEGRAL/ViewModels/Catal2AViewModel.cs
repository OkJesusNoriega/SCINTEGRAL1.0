using System.ComponentModel.DataAnnotations;

namespace SCINTEGRAL.ViewModels
{
    public class Catal2AViewModel
    {
        [Display(Name = "RPU")]
        public string I2aRpu { get; set; } = string.Empty;

        [Display(Name = "Buen Pagador")]
        public int? I2aBuenPagador { get; set; }

        [Display(Name = "Promedio Diario")]
        public decimal? I2aPromedioDiario { get; set; }

        [Display(Name = "Estatus / Tipo Servicio")]
        public int? I2aTipoServicio { get; set; }

        [Display(Name = "Acepta Cheque")]
        public int? I2aAceptaCheque { get; set; }

        [Display(Name = "Tarifa Regulada")]
        public string? I2aTarifaRegulada { get; set; }
    }
}
