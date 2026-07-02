using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SCINTEGRAL.Models;

[PrimaryKey("i9_rpu", "i9_fecha_fac", "i9_tt_ade", "i9_digito", "i9_carcre", "i9_motivo", "i9_sufijo", "i9_sts", "i9_fecha_operacion")]
[Table("CATAL9", Schema = "SCM")]
public partial class CATAL9
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string i9_rpu { get; set; } = null!;

    [Key]
    [Column(TypeName = "datetime")]
    public DateTime i9_fecha_fac { get; set; }

    [Key]
    public int i9_tt_ade { get; set; }

    [Key]
    public short i9_digito { get; set; }

    [Key]
    public short i9_carcre { get; set; }

    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string i9_motivo { get; set; } = null!;

    [Key]
    public int i9_sufijo { get; set; }

    [Key]
    public int i9_sts { get; set; }

    public short? i9_obliga { get; set; }

    public double? i9_saldo { get; set; }

    public double? i9_energia { get; set; }

    public double? i9_iva { get; set; }

    public double? i9_dap { get; set; }

    public double? i9_manto { get; set; }

    public double? i9_intereses { get; set; }

    public double? i9_recargos { get; set; }

    [Key]
    [Column(TypeName = "smalldatetime")]
    public DateTime i9_fecha_operacion { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? i9_fecha_tramite { get; set; }

    public int i9_consec_convenio { get; set; }

    public short? i9_ctl_saldo { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? i9_fecha_act { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? i9_fecha_ven { get; set; }

    public short? i9_status1 { get; set; }

    public short? i9_status2 { get; set; }

    public short? i9_status3 { get; set; }

    public short? i9_status4 { get; set; }

    public short? i9_status5 { get; set; }
}
