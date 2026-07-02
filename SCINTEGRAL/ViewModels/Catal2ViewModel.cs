using System;
using System.ComponentModel.DataAnnotations;

namespace SCINTEGRAL.ViewModels
{
    public class Catal2ViewModel
    {
        [Display(Name = "RPU")]
        public string C2sRpu { get; set; } = string.Empty;

        [Display(Name = "IVA")]
        public string? C2sIva { get; set; }

        [Display(Name = "Tarifa Aux")]
        public string? C2sTaraux { get; set; }

        [Display(Name = "Giro")]
        public string? C2sGiro { get; set; }

        [Display(Name = "Hilos")]
        public string? C2sHilos { get; set; }

        [Display(Name = "Carga Inst.")]
        public double? C2sCargaInst { get; set; }

        [Display(Name = "Carga Cont.")]
        public double? C2sCargaCont { get; set; }

        [Display(Name = "Tipo Suministro")]
        public int? C2sTipoSuministro { get; set; }

        [Display(Name = "Nombre")]
        public string? C2sNombre { get; set; }

        [Display(Name = "Dirección")]
        public string? C2sDireccion { get; set; }

        [Display(Name = "Colonia")]
        public string? C2sColonia { get; set; }

        [Display(Name = "Calle Ad. 1")]
        public string? C2sCalleAd1 { get; set; }

        [Display(Name = "Calle Ad. 2")]
        public string? C2sCalleAd2 { get; set; }

        [Display(Name = "Depósito")]
        public double? C2sDeposito { get; set; }

        [Display(Name = "Envío Recibo")]
        public string? C2sEnvioRecibo { get; set; }

        [Display(Name = "Fecha Alta")]
        public DateTime? C2sFechaAlta { get; set; }

        [Display(Name = "RFC")]
        public string? C2sRfc { get; set; }

        [Display(Name = "Empleado")]
        public int? C2sEmpleado { get; set; }

        [Display(Name = "Cve Empresa")]
        public string? C2sEmpresa { get; set; }

        [Display(Name = "Tipo VI")]
        public string? C2sTipoVi { get; set; }

        [Display(Name = "Fecha VI")]
        public DateTime? C2sFechaVi { get; set; }

        [Display(Name = "Núm. Notificación")]
        public int? C2sNumNotif { get; set; }

        [Display(Name = "Región")]
        public int? C2sRegion { get; set; }

        [Display(Name = "Tarifa")]
        public string? C2sTarifa { get; set; }
    }
}
