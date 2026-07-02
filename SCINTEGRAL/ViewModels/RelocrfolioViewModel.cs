using System;
using System.ComponentModel.DataAnnotations;

namespace SCINTEGRAL.ViewModels
{
    public class RelocrfolioViewModel
    {
        [Display(Name = "RPU")]
        public string RRF_RPU { get; set; }

        [Display(Name = "Periodo (AAAAMM)")]
        public string RRF_AAAAMM { get; set; }

        [Display(Name = "Tipo")]
        public string RRF_TIPO { get; set; }

        [Display(Name = "Dígito")]
        public string RRF_DIGITO { get; set; }

        [Display(Name = "Folio")]
        public string RRF_FOLIO { get; set; }

        [Display(Name = "Serie")]
        public string RRF_SERIE { get; set; }

        [Display(Name = "Estatus")]
        public string RRF_ESTATUS { get; set; }

        [Display(Name = "Fecha y Hora")]
        public string RRF_FECHAHORA { get; set; }

        [Display(Name = "UID / UUID")]
        public string RRF_UID { get; set; }
    }
}