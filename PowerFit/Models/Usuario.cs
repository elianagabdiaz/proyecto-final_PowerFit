using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PowerFit.Models;

[Index("Correo", Name = "UQ__Usuarios__60695A191D05733E", IsUnique = true)]
public partial class Usuario
{
    [Key]
    public int IdUsuario { get; set; }

    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [StringLength(100)]
    public string Correo { get; set; } = null!;

    [StringLength(100)]
    public string Contrasena { get; set; } = null!;

    [StringLength(20)]
    public string Rol { get; set; } = null!;
}
