using System;
using System.Linq;

namespace SCINTEGRAL.Helpers
{
    public static class RpuHelper
    {
        /// <summary>
        /// Valida estructura del RPU CFE
        ///
        /// Posiciones:
        /// 1-3  Agencia
        /// 4-5  Año contrato
        /// 6-7  Mes contrato
        /// 8-11 Consecutivo
        /// 12   Dígito verificador
        /// </summary>
        public static bool EsRpuValido(string? rpu)
        {
            if (string.IsNullOrWhiteSpace(rpu))
                return false;


            // Debe tener 12 caracteres
            if (rpu.Length != 12)
                return false;


            // Solo números
            if (!rpu.All(char.IsDigit))
                return false;


            // Agencia (primeros 3 dígitos)
            string agencia = rpu.Substring(0, 3);


            // No permitir agencia 000
            if (agencia == "000")
                return false;

            // Agencia CFE debe iniciar con 5
            if (!agencia.StartsWith("5"))
                return false;

            // Mes posiciones 6 y 7
            if (!int.TryParse(rpu.Substring(5, 2), out int mes))
                return false;


            // El mes 00 no existe
            if (mes < 1 || mes > 12)
                return false;


            return true;
        }


        /// <summary>
        /// Obtiene el año de contrato
        /// Posiciones 4-5
        /// </summary>
        public static int ObtenerAnioContrato(string rpu)
        {
            if (string.IsNullOrWhiteSpace(rpu) || rpu.Length != 12)
                return -1;


            return int.Parse(rpu.Substring(3, 2));
        }


        /// <summary>
        /// Obtiene mes de contrato
        /// Posiciones 6-7
        /// </summary>
        public static int ObtenerMesContrato(string rpu)
        {
            if (string.IsNullOrWhiteSpace(rpu) || rpu.Length != 12)
                return -1;


            return int.Parse(rpu.Substring(5, 2));
        }


        /// <summary>
        /// Valida rango de meses CFE
        /// </summary>
        public static bool EsMesValido(int mes)
        {
            return mes >= 1 && mes <= 12;
        }


        /// <summary>
        /// Limpia espacios del RPU
        /// </summary>
        public static string LimpiarRpu(string? rpu)
        {
            return rpu?.Trim() ?? string.Empty;
        }

        // Agencia válida
        public static bool EsAgenciaValida(string rpu)
        {
            if (string.IsNullOrWhiteSpace(rpu))
                return false;

            string agencia = rpu.Substring(0, 3);

            return agencia.StartsWith("5");
        }
       
    }
}