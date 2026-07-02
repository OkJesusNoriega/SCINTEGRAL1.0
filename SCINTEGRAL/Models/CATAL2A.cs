using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SCINTEGRAL.Models;

[Keyless]
[Table("CATAL2A", Schema = "SCM")]
[Index("i2a_tipo_servicio", Name = "IDX_CATAL2A_01")]
[Index("i2a_tipo_servicio", Name = "IDX_CATAL2A_02")]
[Index("i2a_rpu", Name = "IDX_CATAL2A_03")]
[Index("i2a_tipo_servicio", "i2a_campos_dk", Name = "IDX_CATAL2A_06")]
public partial class CATAL2A
{
    [StringLength(12)]
    [Unicode(false)]
    public string i2a_rpu { get; set; } = null!;

    public int? i2a_tipo_servicio { get; set; }

    [Column(TypeName = "decimal(18, 6)")]
    public decimal? i2a_promedio_diario { get; set; }

    public int? i2a_adeudos { get; set; }

    public int? i2a_clave_si_estimado { get; set; }

    public int? i2a_control_inspecc { get; set; }

    public int? i2a_contador_estims { get; set; }

    public int? i2a_contador_quejas { get; set; }

    public int? i2a_contador_inspec { get; set; }

    public int? i2a_contador_cortes { get; set; }

    public int? i2a_contador_anomal { get; set; }

    public int? i2a_contador_ajuste { get; set; }

    public int? i2a_contador_buenpg { get; set; }

    public int? i2a_buen_pagador { get; set; }

    public int? i2a_acepta_cheque { get; set; }

    public int? i2a_control_dac { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string? i2a_id_usuario { get; set; }

    [StringLength(6)]
    [Unicode(false)]
    public string? i2a_campos_dk { get; set; }

    public int? i2a_buro { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? i2a_tarifa_regulada { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? i2a_cli_distinguido { get; set; }
}
