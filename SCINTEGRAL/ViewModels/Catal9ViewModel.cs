using System;
using System.ComponentModel.DataAnnotations;

namespace SCINTEGRAL.ViewModels
{
    public class Catal9ViewModel
    {
        [Display(Name = "RPU")]
        public string I9Rpu { get; set; } = string.Empty;

        [Display(Name = "Fecha Facturación")]
        public DateTime I9FechaFac { get; set; }

        [Display(Name = "Tipo Adeudo")]
        public int I9TipoAde { get; set; }

        [Display(Name = "Dígito")]
        public short I9Digito { get; set; }

        [Display(Name = "Cargo/Crédito")]
        public short I9CarCre { get; set; }

        [Display(Name = "Motivo")]
        public string I9Motivo { get; set; } = string.Empty;

        [Display(Name = "Saldo")]
        public double? I9Saldo { get; set; }

        [Display(Name = "Energía")]
        public double? I9Energia { get; set; }

        [Display(Name = "IVA")]
        public double? I9Iva { get; set; }

        [Display(Name = "DAP")]
        public double? I9Dap { get; set; }

        [Display(Name = "Intereses")]
        public double? I9Intereses { get; set; }

        [Display(Name = "Fecha Operación")]
        public DateTime I9FechaOperacion { get; set; }

        [Display(Name = "Fecha Vencimiento")]
        public DateTime? I9FechaVen { get; set; }

        [Display(Name = "Estatus")]
        public int I9Sts { get; set; }
    }
}