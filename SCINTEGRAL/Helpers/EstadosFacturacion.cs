namespace SCINTEGRAL.Helpers
{
    public static class EstadosFacturacion
    {
        // 🟢 PAGADOS
        public static readonly int[] Pagados =
        {
            1, 3, 4, 6, 8, 10, 12, 13, 14, 16,
            37, 38, 64, 65, 66, 70, 72, 74,
            77, 86, 91, 95
        };

        // 🔴 VIGENTES / ADEUDOS
        public static readonly int[] Vigentes =
        {
            0, 5, 9, 11, 17, 18, 61, 62,
            63, 73, 76, 78, 85, 87, 96
        };

        // ⚪ CANCELADOS
        public static readonly int[] Cancelados =
        {
            2, 7, 19, 20, 71
        };

        // 🟡 DOCUMENTOS / CONVENIOS
        public static readonly int[] Documentos =
        {
            15, 40, 41, 42, 43, 44, 45, 46,
            47, 48, 49, 50, 51, 52, 53, 54,
            55, 56, 57, 58, 59, 60, 67, 68,
            69, 75, 80, 84, 88
        };

        public static bool EsPagado(int? clave)
        {
            return clave.HasValue && Pagados.Contains(clave.Value);
        }

        public static string ObtenerBadge(int? clave)
        {
            if (clave.HasValue)
            {
                if (Pagados.Contains(clave.Value))
                    return "bg-success";

                if (Vigentes.Contains(clave.Value))
                    return "bg-danger";

                if (Cancelados.Contains(clave.Value))
                    return "bg-purple";

                if (Documentos.Contains(clave.Value))
                    return "bg-warning text-dark";
            }

            return "bg-secondary";
        }
    }
}