using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SCINTEGRAL.Models;

[PrimaryKey("c1_division", "c1_zona", "c1_agencia", "c1_poblacion", "c1_ruta", "c1_ciclo")]
[Table("CATAL1", Schema = "SCM")]
public partial class CATAL1
{
    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string c1_division { get; set; } = null!;

    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string c1_zona { get; set; } = null!;

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string c1_agencia { get; set; } = null!;

    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string c1_poblacion { get; set; } = null!;

    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string c1_ruta { get; set; } = null!;

    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string c1_ciclo { get; set; } = null!;

    public int? c1_tipo_facturacion { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? c1_edo { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? c1_mpio { get; set; }

    public int? c1_capturado_facturado { get; set; }

    public int? c1_codigo_postal { get; set; }

    public short? c1_entrada_verano { get; set; }

    public int? c1_cantidad_servicios { get; set; }

    public int? c1_cantidad_medidores { get; set; }

    public int? c1_lecturas_tomadas { get; set; }

    public int? c1_region_impuestos { get; set; }

    public DateOnly? c1_ultimo_mes_facturado { get; set; }

    public short? c1_wr_status { get; set; }

    public short? c1_status_fecha { get; set; }
}
