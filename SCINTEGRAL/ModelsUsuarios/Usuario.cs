using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SCINTEGRAL.ModelsUsuarios;

[Index("Email", Name = "UQ__Usuarios__A9D105345BCB2AF4", IsUnique = true)]
[Index("RPE", Name = "UQ__Usuarios__CAFF7994E6573FAF", IsUnique = true)]
public partial class Usuario
{
    [Key]
    public int IdUsuario { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string RPE { get; set; } = null!;

    [StringLength(256)]
    public string Email { get; set; } = null!;

    [StringLength(256)]
    public string Nombre { get; set; } = null!;

    [StringLength(256)]
    public string Apellido_Paterno { get; set; } = null!;

    [StringLength(256)]
    public string Apellido_Materno { get; set; } = null!;

    [StringLength(72)]
    public string PasswordHash { get; set; } = null!;

    [StringLength(20)]
    public string Rol { get; set; } = "Empleado";

    public bool Activo { get; set; } = true;

    [Column(TypeName = "datetime")]
    public DateTime? FechaCreacion { get; set; }
}
