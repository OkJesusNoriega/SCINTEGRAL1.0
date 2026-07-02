using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SCINTEGRAL.Models;

[PrimaryKey("NUMED", "CVEMED", "RPU", "AAMM_FAC", "TIPO_FAC", "DIGITO", "TIPO_MOV")]
[Table("CATALL", Schema = "SCM")]
[Index("CVEMED", "RPU", "AAMM_FAC", "TIPO_MOV", "FF_HH", Name = "IDX_CATALL_02")]
[Index("ANOM_ACCION", Name = "IDX_CATALL_03")]
[Index("CVEMED", "RPU", "AAMM_FAC", "TIPO_MOV", "FF_HH", Name = "IDX_CATALL_04")]
public partial class CATALL
{
    [Key]
    [StringLength(7)]
    [Unicode(false)]
    public string NUMED { get; set; } = null!;

    [Key]
    public short CVEMED { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string RPU { get; set; } = null!;

    [Key]
    [Column(TypeName = "datetime")]
    public DateTime AAMM_FAC { get; set; }

    [Key]
    public int TIPO_FAC { get; set; }

    [Key]
    public short DIGITO { get; set; }

    [Key]
    public int TIPO_MOV { get; set; }

    public double? LECTURA { get; set; }

    public double? CONSUMO { get; set; }

    public int? ANOM_ACCION { get; set; }

    public int? ANOM_INFORM { get; set; }

    public int? ANOM_SISTEMA { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? FF_HH { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? RPE { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? IL_UTIL { get; set; }
}
