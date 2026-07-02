using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SCINTEGRAL.Models;

[Table("MAIL", Schema = "SCM")]
public partial class MAIL
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string RPU { get; set; } = null!;

    [Column("MAIL")]
    [StringLength(50)]
    [Unicode(false)]
    public string? MAIL1 { get; set; }

    [Column("MAIL1")]
    [StringLength(50)]
    [Unicode(false)]
    public string? MAIL11 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? MAIL2 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? EMPRESA { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? EMPRESA2 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? EMPRESA3 { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? IMP_REC { get; set; }

    public DateOnly? FECHA { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? ORIGEN { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string? PIN2 { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string? PIN3 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? FLAG_PUBLICIDAD { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? FLAG_REGISTRO { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? FLAG_DENUNCIAS { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? FLAG_QUEJAS_SUG { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string? TELEFONO_PARTICULAR { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? EJECUTIVO { get; set; }
}
