using System;
using System.ComponentModel.DataAnnotations;

namespace SCINTEGRAL.ViewModels
{
    public class DatosFiscalesViewModel
    {
        [Display(Name = "RPU")]
        public string DF_RPU { get; set; }

        [Display(Name = "Uso CFDI")]
        public string DF_USO_CFDI { get; set; }

        [Display(Name = "Fecha Modificación")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
        public DateTime? DF_FECHA_MOD { get; set; }

        [Display(Name = "Razón Social")]
        public string DF_RAZON_SOCIAL { get; set; }

        [Display(Name = "RFC")]
        public string DF_RFC { get; set; }

        [Display(Name = "Código Postal")]
        public string DF_CODPOSTAL { get; set; }

        [Display(Name = "Calle")]
        public string DF_CALLE { get; set; }

        [Display(Name = "Num. Ext.")]
        public string DF_NUM_EXT { get; set; }

        [Display(Name = "Num. Int.")]
        public string DF_NUM_INT { get; set; }

        [Display(Name = "Colonia")]
        public string DF_COLONIA { get; set; }

        [Display(Name = "Población")]
        public string DF_POBLACION { get; set; }

        [Display(Name = "Estado")]
        public string DF_ESTADO { get; set; }

        [Display(Name = "Municipio")]
        public string DF_MUNICIPIO { get; set; }

        [Display(Name = "Régimen Fiscal")]
        public string DF_REGIMEN_FISCAL { get; set; }
    }
}