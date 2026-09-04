using System;
using System.Collections.Generic;

namespace SCINTEGRAL.ViewModels
{
    public class FiltroBusquedaModel
    {
        public string CriterioRPU { get; set; }
        public string CriterioNombre { get; set; }
    }

    public class ClienteResultadoViewModel
    {
        public string RPU { get; set; }
        public string Nombre { get; set; }
        public string RFC { get; set; }
        public string Tarifa { get; set; }
    }

    public class DetalleClienteConsolidadoViewModel
    {
        // Sección 2: Datos del Cliente
        public string RPU { get; set; }
        public string NumCta { get; set; }
        public string Nombre { get; set; }
        public string Domicilio { get; set; }
        public string Colonia { get; set; }
        public string Municipio { get; set; }
        public string Estado { get; set; }
        public string CodigoPostal { get; set; }
        public string Tarifa { get; set; }
        public string EstatusOriginal { get; set; }
        public string Division { get; set; }
        public string Zona { get; set; }
        public string Correo { get; set; }
        public string RFC { get; set; }
        public string Empresa { get; set; }
        public string EnvioRecibo { get; set; }
        public string Giro { get; set; }
        public string Telefono { get; set; }
        public string EstatusTraducido
        {
            get
            {
                return EstatusOriginal == "ACTIVO" ? "ACTIVO" : "CANCELADO";
            }
        }
        // Sección 3: Resumen Financiero (Cambiados a double? y DateTime? para coincidir con tu BD)
        public double? ConsumoPromedioKwh { get; set; }
        public DateTime? FechaUltimoPago { get; set; }
        public int? NumeroReconexiones { get; set; }
        public double? SaldoTotal { get; set; }
        public int? CantAdeudos { get; set; }

        // Sección 4: Medidor Instalado
        public string MedidorNumero { get; set; }
        public string MedidorMarca { get; set; }
        public string MedidorModelo { get; set; }
        public string MedidorTipo { get; set; }
        public string MedidorFactor { get; set; }
        public string MedidorFechaInstalacion { get; set; }

        public List<FacturacionItemViewModel> HistorialFacturacion { get; set; } = new List<FacturacionItemViewModel>();
        public List<LecturaItemViewModel> HistorialLecturas { get; set; } = new List<LecturaItemViewModel>();
    }

    public class FacturacionItemViewModel
    {
        public DateTime? Periodo { get; set; }
        public double? ImporteFacturado { get; set; }
        public double? ImportePagado { get; set; }
        public double? Saldo { get; set; }
        public DateTime? FechaVencimiento { get; set; }
        public string Estatus { get; set; } = "-";
        public int? ClaveEstatus { get; set; }
        public string BadgeClass { get; set; } = "bg-secondary";
    }

    public class LecturaItemViewModel
    {
        public string Periodo { get; set; }
        public string LecturaActual { get; set; }
        public string LecturaAnterior { get; set; }
        public string ConsumoKwh { get; set; }
        public string TipoLecturaCodigo { get; set; }
        public string Fecha { get; set; } // Si en la BD es DateTime o string se procesa en el controlador

        public string TipoLecturaTraducido => TipoLecturaCodigo == "R" ? "Real" :
                                              TipoLecturaCodigo == "E" ? "Estimada" : "Promedio";
    }

    public class ExpedienteExcelDto
    {
        
            public string RPU { get; set; }
            public string NumCta { get; set; }
            public string Nombre { get; set; }
            public string Empresa { get; set; } = "0";
            public string? DescripcionEmpresa { get; set; }
            public string Tarifa { get; set; }
            public string EnvioRecibo { get; set; }
            public string RFC { get; set; }

            public string TipoServicio { get; set; }
            public string DescripcionTipoServicio { get; set; }

            public string Mail { get; set; }
            public string Direccion { get; set; }

            public string Colonia { get; set; }
            public string NombreColonia { get; set; }

            public string CalleAd1 { get; set; }
            public string CalleAd2 { get; set; }

            public string Municipio { get; set; }
            public string NombreMunicipio { get; set; }

            public string Giro { get; set; }
            public string Telefono { get; set; }
            public string Celular { get; set; }

            public string Adeudo { get; set; }
            public string CantAde { get; set; }
        
    }
}