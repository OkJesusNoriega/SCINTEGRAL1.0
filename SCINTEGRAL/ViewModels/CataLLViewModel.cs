using System;
using System.ComponentModel.DataAnnotations;

namespace SCINTEGRAL.ViewModels
{
    public class CatallViewModel
    {
        [Display(Name = "Número de Medidor")]
        public string NUMED { get; set; }

        [Display(Name = "Clave Medidor")]
        public short CVEMED { get; set; }

        [Display(Name = "RPU")]
        public string RPU { get; set; }

        [Display(Name = "Año-Mes Facturación")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM}")]
        public DateTime AAMM_FAC { get; set; }

        [Display(Name = "Tipo Facturación")]
        public int TIPO_FAC { get; set; }

        [Display(Name = "Dígito")]
        public short DIGITO { get; set; }

        [Display(Name = "Tipo Movimiento")]
        public int TIPO_MOV { get; set; }

        [Display(Name = "Lectura")]
        [DisplayFormat(DataFormatString = "{0:N2}")]
        public double? LECTURA { get; set; }

        [Display(Name = "Consumo")]
        [DisplayFormat(DataFormatString = "{0:N2}")]
        public double? CONSUMO { get; set; }

        [Display(Name = "Fecha y Hora Lectura")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}")]
        public DateTime? FF_HH { get; set; }

        [Display(Name = "RPE")]
        public string RPE { get; set; }
    }
}