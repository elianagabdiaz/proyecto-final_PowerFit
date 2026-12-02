using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PowerFit.Models;

public partial class Plan
{
    [Key]
    public int IdPlan { get; set; }

    [StringLength(50)]
    public string Nombre { get; set; } = null!;

    [Column(TypeName = "decimal(10, 2)")]
    public decimal Precio { get; set; }

    public int DuracionDias { get; set; }

    [InverseProperty("IdPlanNavigation")]
    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();
}
