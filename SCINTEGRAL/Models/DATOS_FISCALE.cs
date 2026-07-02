using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SCINTEGRAL.Models;

[PrimaryKey("df_rpu", "df_uso_cfdi", "df_fecha_mod")]
[Table("DATOS_FISCALES", Schema = "SCM")]
public partial class DATOS_FISCALE
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string df_rpu { get; set; } = null!;

    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string df_uso_cfdi { get; set; } = null!;

    [Key]
    [Column(TypeName = "smalldatetime")]
    public DateTime df_fecha_mod { get; set; }

    [StringLength(254)]
    [Unicode(false)]
    public string? df_razon_social { get; set; }

    [StringLength(13)]
    [Unicode(false)]
    public string? df_rfc { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string? df_codPostal { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? df_calle { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? df_num_ext { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? df_num_int { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? df_colonia { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? df_poblacion { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string? df_estado { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? df_municipio { get; set; }

    [StringLength(6)]
    [Unicode(false)]
    public string? df_cve_colonia { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? df_cve_estado { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? df_cve_municipio { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string? df_entreCalles { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? df_fisica_moral { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? df_regimen_fiscal { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string? df_cve_residencia_ext { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? df_reg_id_ext { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? df_timbra_si_no { get; set; }

    public byte? df_valsat { get; set; }
}
