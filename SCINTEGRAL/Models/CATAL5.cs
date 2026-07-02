using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SCINTEGRAL.Models;

[Table("CATAL5", Schema = "SCM")]
[Index("i5_ciclo", "i5_division", "i5_zona", "i5_agencia", "i5_poblacion", "i5_ruta", Name = "IDX_CATAL5_02")]
[Index("i5_rpu", "i5_division", Name = "IDX_CATAL5_03")]
[Index("i5_division", "i5_ciclo", Name = "IDX_CATAL5_1")]
public partial class CATAL5
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string i5_rpu { get; set; } = null!;

    [StringLength(2)]
    [Unicode(false)]
    public string? i5_ciclo { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? i5_division { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? i5_zona { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? i5_agencia { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? i5_poblacion { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? i5_ruta { get; set; }

    [StringLength(6)]
    [Unicode(false)]
    public string? i5_folio { get; set; }

    public short? i5_status { get; set; }
}
