using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PowerFit.Models;

public partial class Pago
{
    [Key]
    public int IdPago { get; set; }

    public int IdMiembro { get; set; }

    public int IdPlan { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal Monto { get; set; }

    public DateOnly FechaPago { get; set; }

    public DateOnly FechaVencimiento { get; set; }

    [ForeignKey("IdMiembro")]
    [InverseProperty("Pagos")]
    public virtual Miembro IdMiembroNavigation { get; set; } = null!;

    [ForeignKey("IdPlan")]
    [InverseProperty("Pagos")]
    public virtual Plan IdPlanNavigation { get; set; } = null!;
}
