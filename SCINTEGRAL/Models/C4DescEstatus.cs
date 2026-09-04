using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCINTEGRAL.Models

{
    [Table("C4_DESC_ESTATUS", Schema = "dbo")]
    public class C4DescEstatus
    {
        [Key]
        [Column("CLAVE")]
        public int Clave { get; set; }

        [Column("DESCRIPCION")]
        [StringLength(100)]
        public string Descripcion { get; set; } = string.Empty;
    }
}