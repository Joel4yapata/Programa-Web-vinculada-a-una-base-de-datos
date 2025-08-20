using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace PD3Object.Models;

public partial class Pd3objectsContext : DbContext
{
    public Pd3objectsContext()
    {
    }

    public Pd3objectsContext(DbContextOptions<Pd3objectsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Arma> Armas { get; set; }

    public virtual DbSet<SlotInventario> SlotInventarios { get; set; }

    public virtual DbSet<TipoArma> TipoArmas { get; set; }

    public virtual DbSet<TipoDisparo> TipoDisparos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder){ }
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//        => optionsBuilder.UseSqlServer("Server=localhost;Database=PD3objects;Integrated Security=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Arma>(entity =>
        {
            entity.HasKey(e => e.IdArma);

            entity.ToTable("Arma");

            entity.Property(e => e.IdArma)
                .ValueGeneratedNever()
                .HasColumnName("idArma");
            entity.Property(e => e.Availability)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("availability");
            entity.Property(e => e.DamageMax).HasColumnName("damageMax");
            entity.Property(e => e.DamageMin).HasColumnName("damageMin");
            entity.Property(e => e.DisparoRatio).HasColumnName("disparoRatio");
            entity.Property(e => e.FechaAdded).HasColumnName("fechaAdded");
            entity.Property(e => e.IdInvSlot).HasColumnName("idInvSlot");
            entity.Property(e => e.IdTipoArma).HasColumnName("idTipoArma");
            entity.Property(e => e.IdTipoDisparo).HasColumnName("idTipoDisparo");
            entity.Property(e => e.MaxAmmo).HasColumnName("maxAmmo");
            entity.Property(e => e.MaxLevel).HasColumnName("maxLevel");
            entity.Property(e => e.NombreArma)
                .HasMaxLength(99)
                .IsUnicode(false)
                .HasColumnName("nombreArma");
            entity.Property(e => e.Precio)
                .HasColumnType("money")
                .HasColumnName("precio");
            entity.Property(e => e.Recamara).HasColumnName("recamara");

            entity.HasOne(d => d.IdInvSlotNavigation).WithMany(p => p.Armas)
                .HasForeignKey(d => d.IdInvSlot)
                .HasConstraintName("Slot del inventario Matched");

            entity.HasOne(d => d.IdTipoArmaNavigation).WithMany(p => p.Armas)
                .HasForeignKey(d => d.IdTipoArma)
                .HasConstraintName("Tipo de arma Matched");

            entity.HasOne(d => d.IdTipoDisparoNavigation).WithMany(p => p.Armas)
                .HasForeignKey(d => d.IdTipoDisparo)
                .HasConstraintName("Tipo de Disparo Matched");
        });

        modelBuilder.Entity<SlotInventario>(entity =>
        {
            entity.HasKey(e => e.IdInvSlot);

            entity.ToTable("slotInventario");

            entity.Property(e => e.IdInvSlot)
                .ValueGeneratedNever()
                .HasColumnName("idInvSlot");
            entity.Property(e => e.Descripción)
                .HasMaxLength(99)
                .IsUnicode(false)
                .HasColumnName("descripción");
            entity.Property(e => e.InvSlotName)
                .HasMaxLength(99)
                .IsUnicode(false)
                .HasColumnName("invSlotName");
        });

        modelBuilder.Entity<TipoArma>(entity =>
        {
            entity.HasKey(e => e.IdTipoArma);

            entity.ToTable("tipoArma");

            entity.Property(e => e.IdTipoArma)
                .ValueGeneratedNever()
                .HasColumnName("idTipoArma");
            entity.Property(e => e.NombreTipoArma)
                .HasMaxLength(99)
                .IsUnicode(false)
                .HasColumnName("nombreTipoArma");
        });

        modelBuilder.Entity<TipoDisparo>(entity =>
        {
            entity.HasKey(e => e.IdTipoDisparo);

            entity.ToTable("tipoDisparo");

            entity.Property(e => e.IdTipoDisparo)
                .ValueGeneratedNever()
                .HasColumnName("idTipoDisparo");
            entity.Property(e => e.Descripción)
                .HasMaxLength(99)
                .IsUnicode(false)
                .HasColumnName("descripción");
            entity.Property(e => e.NombreTipoDisparo)
                .HasMaxLength(99)
                .IsUnicode(false)
                .HasColumnName("nombreTipoDisparo");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
