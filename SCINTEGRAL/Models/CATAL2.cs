using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SCINTEGRAL.Models;

[Table("CATAL2", Schema = "SCM")]
public partial class CATAL2
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string c2s_rpu { get; set; } = null!;

    [StringLength(2)]
    [Unicode(false)]
    public string? c2s_tarifa { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? c2s_taraux { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? c2s_giro { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? c2s_hilos { get; set; }

    public double? c2s_carga_inst { get; set; }

    public double? c2s_carga_cont { get; set; }

    public int? c2s_tipo_suministro { get; set; }

    public int? c2s_medidores { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? c2s_nombre { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? c2s_direccion { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? c2s_colonia { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? c2s_calle_ad1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? c2s_calle_ad2 { get; set; }

    public double? c2s_deposito { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? c2s_envio_recibo { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? c2s_fecha_alta { get; set; }

    [StringLength(13)]
    [Unicode(false)]
    public string? c2s_rfc { get; set; }

    public int? c2s_empleado { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? c2s_cve_al_lecturista { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? c2s_localizacion_med { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? c2s_empresa { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? c2s_tipo_vi { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? c2s_fecha_vi { get; set; }

    public int? c2s_num_notif { get; set; }

    public int? c2s_region { get; set; }

    public int? c2s_rango_t9 { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? c2s_tarifa_t9 { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? c2s_tarifa_dac { get; set; }

    public int? c2s_kt_sincargo { get; set; }

    public int? c2s_focos_desc { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? c2s_sin_desc_agrad { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? c2s_pxp { get; set; }

    public int? c2s_fecln_tab { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? c2s_tabest_am { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? c2s_iva { get; set; }

    public short? c2s_cliente_pluz { get; set; }

    [StringLength(6)]
    [Unicode(false)]
    public string? c2s_giro_scian { get; set; }

    public short? c2s_status { get; set; }

    public short? c2s_status_vi { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? c2s_tar_autogestion { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? c2s_foto_med { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? C2S_DISPARO { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? C2S_LYFEST_AM { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? C2s_RMU { get; set; }

    [StringLength(6)]
    [Unicode(false)]
    public string? C2s_VOLTAJE { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? C2s_GESTOR { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string? C2s_FQTOATD { get; set; }
}
