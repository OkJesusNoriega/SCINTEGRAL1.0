using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SCINTEGRAL.Models;

[PrimaryKey("I3_NUMED", "I3_CVMED", "I3_STATUS", "I3_RPU")]
[Table("CATAL3", Schema = "SCM")]
[Index("I3_CVMED", "I3_NUMED", "I3_STATUS", Name = "IDX_CATAL3_01")]
public partial class CATAL3
{
    [Key]
    [StringLength(7)]
    [Unicode(false)]
    public string I3_NUMED { get; set; } = null!;

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string I3_CVMED { get; set; } = null!;

    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string I3_STATUS { get; set; } = null!;

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string I3_RPU { get; set; } = null!;

    [StringLength(4)]
    [Unicode(false)]
    public string? I3_CODIGO_MED { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? I3_CODIGO_LOT { get; set; }

    public int? I3_CARATULAS { get; set; }

    public int? I3_MULTIPLICADOR { get; set; }

    public int? I3_CLAVE_PROCESO { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? I3_SELLO_MED { get; set; }
}
