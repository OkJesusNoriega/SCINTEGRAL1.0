using System;
using System.ComponentModel.DataAnnotations;

namespace SCINTEGRAL.ViewModels
{
    public class CatalRmuViewModel
    {
        [Required]
        [StringLength(12)]
        [Display(Name = "RPU")]
        public string RPU { get; set; }

        [Required]
        [StringLength(5)]
        [Display(Name = "Código Postal")]
        public string CODIGO_POSTAL { get; set; }

        [Required]
        [StringLength(6)]
        [Display(Name = "Fecha (AAMM)")]
        public string FECHA { get; set; }

        [Required]
        [StringLength(3)]
        [Display(Name = "Folio")]
        public string FOLIO { get; set; }

        [Required]
        [StringLength(1)]
        [Display(Name = "Suministrador")]
        public string SUMINISTRADOR { get; set; }

        [Required]
        [StringLength(18)]
        [Display(Name = "CURP")]
        public string CURP { get; set; }
    }
}