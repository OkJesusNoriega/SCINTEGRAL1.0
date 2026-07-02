using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SCINTEGRAL.Models;

[Keyless]
[Table("CATALRMU", Schema = "SCM")]
[Index("RPU", Name = "IDX_RMU_01")]
public partial class CATALRMU
{
    [StringLength(12)]
    [Unicode(false)]
    public string RPU { get; set; } = null!;

    [StringLength(5)]
    [Unicode(false)]
    public string CODIGO_POSTAL { get; set; } = null!;

    [StringLength(6)]
    [Unicode(false)]
    public string FECHA { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string FOLIO { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string SUMINISTRADOR { get; set; } = null!;

    [StringLength(25)]
    [Unicode(false)]
    public string? LLAVE1 { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? CURP { get; set; }
}
