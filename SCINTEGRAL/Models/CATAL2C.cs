namespace SCINTEGRAL.Models
{
    public class CATAL2C
    {
        public string I2C_RPU { get; set; } = null!; // PK (not null)

        public string? I2C_PERS_FISICA_MORAL { get; set; }
        public string? I2C_TIPO_DOC_ACREDITA_PERS { get; set; }
        public string? I2C_NUM_DOC_ACREDITA_PERS { get; set; }
        public string? I2C_APELLIDO_PATERNO { get; set; }
        public string? I2C_APELLIDO_MATERNO { get; set; }
        public string? I2C_NOMBRE_1 { get; set; }
        public string? I2C_NOMBRE_2 { get; set; }
        public string? I2C_CURP { get; set; }
        public string? I2C_CALLE { get; set; }
        public string? I2C_NUMERO_EXTERIOR { get; set; }
        public string? I2C_NUMERO_INTERIOR { get; set; }
        public string? I2C_TELEFONO_CEL { get; set; }
        public string? I2C_CORREO_ELECTRONICO { get; set; }
        public string? I2C_TARIFA_REGULADA { get; set; }
        public string? I2C_DIVISION_PROPIETARIA { get; set; }
        public string? I2C_SOLICITUD { get; set; }
        public string? I2C_TIPO_SOLIC { get; set; }
        public string? I2C_GEO_X { get; set; }
        public string? I2C_GEO_Y { get; set; }
        public string? I2C_TIPO_VIALIDAD { get; set; }
        public string? I2C_TIP_NUM_EXT { get; set; }
        public string? I2C_TIP_NUM_INT { get; set; }
        public string? FILLER { get; set; }
    }
    
}