using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PowerFit.Models;

public partial class Miembro
{
    [Key]
    public int IdMiembro { get; set; }

    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [StringLength(100)]
    public string? Correo { get; set; }

    public DateOnly FechaRegistro { get; set; }

    [InverseProperty("IdMiembroNavigation")]
    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();
}
