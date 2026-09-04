namespace SCINTEGRAL.Models
{
    public class SCCATS_5
    {
        public string TIPO { get; set; } = null!; // PK (not null)
        public string EDO { get; set; } = null!;  // PK (not null)
        public string MUNI { get; set; } = null!; // PK (not null)

        public string? NOMBRE { get; set; }
        public string? NUM_REG { get; set; }
        public string? APLI_DAP { get; set; }
        public string? LADA { get; set; }
        public string? TARIFA { get; set; }
    }
}