namespace SCINTEGRAL.Models
{
    public class SCCATS_L
    {
        public string? TIPO { get; set; }
        public string CLAVE { get; set; } = null!; // PK (not null)
        public string? NOMBRE { get; set; }
        public string? DIVISION { get; set; }
        public string? ZONA { get; set; }
        public string? AGENCIA { get; set; }
        public string? SECTOR { get; set; }
        public int? IMPUESTOS { get; set; } // int en BD (null)
        public string? CODPOSTAL { get; set; }
    }
}