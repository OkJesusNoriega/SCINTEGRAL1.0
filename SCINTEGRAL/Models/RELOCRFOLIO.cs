using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SCINTEGRAL.Models;

[PrimaryKey("RRF_RPU", "RRF_AAAAMM", "RRF_TIPO", "RRF_DIGITO", "RRF_FOLIO", "RRF_SERIE")]
[Table("RELOCRFOLIO", Schema = "SCM")]
[Index("RRF_UID", Name = "idx_facturas")]
public partial class RELOCRFOLIO
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string RRF_RPU { get; set; } = null!;

    [Key]
    [StringLength(7)]
    [Unicode(false)]
    public string RRF_AAAAMM { get; set; } = null!;

    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string RRF_TIPO { get; set; } = null!;

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string RRF_DIGITO { get; set; } = null!;

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string RRF_FOLIO { get; set; } = null!;

    [Key]
    [StringLength(10)]
    [Unicode(false)]
    public string RRF_SERIE { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string RRF_ESTATUS { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? RRF_FECHAHORA { get; set; }

    [StringLength(16)]
    [Unicode(false)]
    public string? RRF_TOTAL { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? RRF_RFC { get; set; }

    [StringLength(108)]
    [Unicode(false)]
    public string? RRF_UID { get; set; }
}
