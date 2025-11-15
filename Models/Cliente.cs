using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PreparacionExamen.Models;

[Table("CLIENTE")]
public partial class Cliente
{
    [Key]
    [Column("NUMERO_DOCUMENTO")]
    [StringLength(20)]
    [Unicode(false)]
    public string NumeroDocumento { get; set; } = null!;

    [Column("TIPO_DOCUMENTO")]
    [StringLength(1)]
    [Unicode(false)]
    public string? TipoDocumento { get; set; }

    [Column("NOMBRES")]
    [StringLength(100)]
    [Unicode(false)]
    public string? Nombres { get; set; }

    [Column("APELLIDOS")]
    [StringLength(100)]
    [Unicode(false)]
    public string? Apellidos { get; set; }

    [Column("SEXO")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Sexo { get; set; }

    [Column("CELULAR")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Celular { get; set; }

    [Column("MAIL")]
    [StringLength(100)]
    [Unicode(false)]
    public string? Mail { get; set; }

    [Column("ESTADO")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Estado { get; set; }

    [Column("FECHA_CREACION", TypeName = "datetime")]
    public DateTime? FechaCreacion { get; set; }

    [Column("FECHA_MODIFICACION", TypeName = "datetime")]
    public DateTime? FechaModificacion { get; set; }
}
