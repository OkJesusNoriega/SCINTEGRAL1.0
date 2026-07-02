using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SCINTEGRAL.Models;

[PrimaryKey("Division", "Zona", "Agencia", "Poblacion", "Ruta", "Ciclo", "Anio", "Tipo", "Mes")]
[Table("CATAL1A", Schema = "SCM")]
public partial class CATAL1A
{
    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string Division { get; set; } = null!;

    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string Zona { get; set; } = null!;

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string Agencia { get; set; } = null!;

    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string Poblacion { get; set; } = null!;

    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string Ruta { get; set; } = null!;

    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string Ciclo { get; set; } = null!;

    [Key]
    public int Anio { get; set; }

    [Key]
    public short Tipo { get; set; }

    [Key]
    public short Mes { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? Fecha_Lec { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? Fecha_fact { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? Fecha_rep { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? Fecha_venc { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? Fecha_cor { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? FEcha_desc { get; set; }

    public short? i1a_status_div { get; set; }
}
