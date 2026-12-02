using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace PowerFit.Models;

public partial class PowerFitContext : DbContext
{
    public PowerFitContext()
    {
    }

    public PowerFitContext(DbContextOptions<PowerFitContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Miembro> Miembros { get; set; }

    public virtual DbSet<Pago> Pagos { get; set; }

    public virtual DbSet<Plan> Planes { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Miembro>(entity =>
        {
            entity.HasKey(e => e.IdMiembro).HasName("PK__Miembros__7B9226C87E7C9C87");
        });

        modelBuilder.Entity<Pago>(entity =>
        {
            entity.HasKey(e => e.IdPago).HasName("PK__Pagos__FC851A3AC204EC1A");

            entity.HasOne(d => d.IdMiembroNavigation).WithMany(p => p.Pagos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Pagos__IdMiembro__5165187F");

            entity.HasOne(d => d.IdPlanNavigation).WithMany(p => p.Pagos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Pagos__IdPlan__52593CB8");
        });

        modelBuilder.Entity<Plan>(entity =>
        {
            entity.HasKey(e => e.IdPlan).HasName("PK__Planes__FB8102AE5F28D452");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__Usuarios__5B65BF97DEF331C9");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
