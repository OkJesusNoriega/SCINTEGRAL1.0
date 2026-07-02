using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SCINTEGRAL.Models;

[PrimaryKey("i4_rpu", "i4_fecha_ade", "i4_tipo_ade", "i4_digito")]
[Table("CATAL4", Schema = "SCM")]
[Index("i4_fecha_ade", "i4_sts", "i4_fecha_operacion", Name = "IDX_CATAL4_02")]
[Index("i4_fecha_ade", "i4_sts", Name = "IDX_CATAL4_04")]
[Index("i4_fecha_ade", "i4_sts", "i4_fecha_operacion", Name = "IDX_CATAL4_08")]
[Index("i4_fecha_ade", "i4_sts", Name = "IDX_CATAL4_10")]
[Index("i4_tipo_ade", Name = "IDX_CATAL4_11")]
public partial class CATAL4
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string i4_rpu { get; set; } = null!;

    [Key]
    [Column(TypeName = "datetime")]
    public DateTime i4_fecha_ade { get; set; }

    [Key]
    public int i4_tipo_ade { get; set; }

    [Key]
    public short i4_digito { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? i4_periodo_consumo_desde { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? i4_periodo_consumo_hasta { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string? i4_kwh { get; set; }

    public double? i4_energia { get; set; }

    public double? i4_impmant { get; set; }

    public double? i4_iva { get; set; }

    public double? i4_dap { get; set; }

    public double? i4_aux1 { get; set; }

    public int? i4_tarifa_fac { get; set; }

    public double? i4_aux2 { get; set; }

    public double? i4_dif_mas { get; set; }

    public double? i4_dif_menos { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? i4_cve_fact { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? i4_car_cre { get; set; }

    public double? i4_total { get; set; }

    public int? i4_sts { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? i4_fecha_operacion { get; set; }

    public int? i4_clave_operacion { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? i4_calve_operador { get; set; }

    public short? i4_wr_status_1 { get; set; }

    public short? i4_wr_status_2 { get; set; }

    public short? i4_wr_status_3 { get; set; }

    public short? i4_wr_status_4 { get; set; }
}
