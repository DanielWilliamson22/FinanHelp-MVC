using System;
using System.Collections.Generic;
using FinanHelp.Models;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace FinanHelp.Data;

public partial class FinanHelpContext : DbContext
{
    public FinanHelpContext()
    {
    }

    public FinanHelpContext(DbContextOptions<FinanHelpContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Alerta> Alerta { get; set; }

    public virtual DbSet<Categoria> Categoria { get; set; }

    public virtual DbSet<Cuenta> Cuenta { get; set; }

    public virtual DbSet<Deuda> Deuda { get; set; }

    public virtual DbSet<Logro> Logro { get; set; }

    public virtual DbSet<Meta> Meta { get; set; }

    public virtual DbSet<Movimiento> Movimiento { get; set; }

    public virtual DbSet<Presupuesto> Presupuesto { get; set; }

    public virtual DbSet<Suscripcion> Suscripcion { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    public virtual DbSet<VistaEstadoFinanciero> VistaEstadoFinanciero { get; set; }

    public virtual DbSet<VistaMovimientosDetallados> VistaMovimientosDetallados { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;database=FinanHelp2;user=root", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.43-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Alerta>(entity =>
        {
            entity.HasKey(e => e.IdAlerta).HasName("PRIMARY");

            entity.ToTable("alerta");

            entity.HasIndex(e => e.IdDeuda, "IdDeuda");

            entity.HasIndex(e => e.IdMeta, "IdMeta");

            entity.HasIndex(e => e.IdPresupuesto, "IdPresupuesto");

            entity.HasIndex(e => e.IdUsuario, "IdUsuario");

            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.Leido).HasDefaultValueSql("'0'");
            entity.Property(e => e.MensajeAlerta).HasColumnType("text");
            entity.Property(e => e.TipoAlerta)
                .HasDefaultValueSql("'Informativa'")
                .HasColumnType("enum('Informativa','Advertencia','Critica','Felicitacion')");
            entity.Property(e => e.TituloAlerta).HasMaxLength(100);

            entity.HasOne(d => d.IdDeudaNavigation).WithMany(p => p.Alerta)
                .HasForeignKey(d => d.IdDeuda)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("alerta_ibfk_4");

            entity.HasOne(d => d.IdMetaNavigation).WithMany(p => p.Alerta)
                .HasForeignKey(d => d.IdMeta)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("alerta_ibfk_2");

            entity.HasOne(d => d.IdPresupuestoNavigation).WithMany(p => p.Alerta)
                .HasForeignKey(d => d.IdPresupuesto)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("alerta_ibfk_3");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Alerta)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("alerta_ibfk_1");
        });

        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.IdCategoria).HasName("PRIMARY");

            entity.ToTable("categoria");

            entity.Property(e => e.NombreCategoria).HasMaxLength(50);
            entity.Property(e => e.TipoOperacion).HasColumnType("enum('Ingreso','Gasto','Transferencia','Inversion')");
        });

        modelBuilder.Entity<Cuenta>(entity =>
        {
            entity.HasKey(e => e.IdCuenta).HasName("PRIMARY");

            entity.ToTable("cuenta");

            entity.HasIndex(e => e.IdUsuario, "IdUsuario");

            entity.Property(e => e.EntidadFinanciera).HasMaxLength(100);
            entity.Property(e => e.EstadoCuenta)
                .HasDefaultValueSql("'Activa'")
                .HasColumnType("enum('Activa','Cerrada')");
            entity.Property(e => e.NombrePersonalizado).HasMaxLength(100);
            entity.Property(e => e.NumeroCuentaBancaria).HasMaxLength(50);
            entity.Property(e => e.SaldoActual)
                .HasPrecision(15, 2)
                .HasDefaultValueSql("'0.00'");
            entity.Property(e => e.TipoCuenta).HasColumnType("enum('Ahorro','Corriente','Digital','Efectivo','Billetera','Credito','Inversion')");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Cuenta)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("cuenta_ibfk_1");
        });

        modelBuilder.Entity<Deuda>(entity =>
        {
            entity.HasKey(e => e.IdDeuda).HasName("PRIMARY");

            entity.ToTable("deuda");

            entity.HasIndex(e => e.IdUsuario, "IdUsuario");

            entity.Property(e => e.Acreedor).HasMaxLength(100);
            entity.Property(e => e.DescripcionDeuda).HasMaxLength(255);
            entity.Property(e => e.EstadoDeuda)
                .HasDefaultValueSql("'Activa'")
                .HasColumnType("enum('Activa','Pagada','Vencida')");
            entity.Property(e => e.MontoTotal).HasPrecision(15, 2);
            entity.Property(e => e.NombreDeuda).HasMaxLength(100);
            entity.Property(e => e.SaldoPendiente).HasPrecision(15, 2);

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Deuda)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("deuda_ibfk_1");
        });

        modelBuilder.Entity<Logro>(entity =>
        {
            entity.HasKey(e => e.IdLogro).HasName("PRIMARY");

            entity.ToTable("logro");

            entity.HasIndex(e => e.IdUsuario, "IdUsuario");

            entity.Property(e => e.DescripcionLogro).HasColumnType("text");
            entity.Property(e => e.FechaObtencion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.PuntosOtorgados).HasDefaultValueSql("'10'");
            entity.Property(e => e.TituloLogro).HasMaxLength(100);

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Logro)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("logro_ibfk_1");
        });

        modelBuilder.Entity<Meta>(entity =>
        {
            entity.HasKey(e => e.IdMeta).HasName("PRIMARY");

            entity.ToTable("meta");

            entity.HasIndex(e => e.IdUsuario, "IdUsuario");

            entity.Property(e => e.DescripcionMeta).HasColumnType("text");
            entity.Property(e => e.EstadoMeta)
                .HasDefaultValueSql("'En_Progreso'")
                .HasColumnType("enum('En_Progreso','Completada','Pausada','Cancelada')");
            entity.Property(e => e.MontoAhorrado)
                .HasPrecision(15, 2)
                .HasDefaultValueSql("'0.00'");
            entity.Property(e => e.MontoObjetivo).HasPrecision(15, 2);
            entity.Property(e => e.NombreMeta).HasMaxLength(100);
            entity.Property(e => e.Prioridad)
                .HasDefaultValueSql("'Media'")
                .HasColumnType("enum('Alta','Media','Baja')");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Meta)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("meta_ibfk_1");
        });

        modelBuilder.Entity<Movimiento>(entity =>
        {
            entity.HasKey(e => e.IdMovimiento).HasName("PRIMARY");

            entity.ToTable("movimiento");

            entity.HasIndex(e => e.IdCategoria, "IdCategoria");

            entity.HasIndex(e => e.IdCuenta, "IdCuenta");

            entity.HasIndex(e => e.IdUsuario, "IdUsuario");

            entity.Property(e => e.Beneficiario).HasMaxLength(100);
            entity.Property(e => e.Descripcion).HasMaxLength(255);
            entity.Property(e => e.FechaMovimiento)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.Monto).HasPrecision(15, 2);

            entity.HasOne(d => d.IdCategoriaNavigation).WithMany(p => p.Movimiento)
                .HasForeignKey(d => d.IdCategoria)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("movimiento_ibfk_2");

            entity.HasOne(d => d.IdCuentaNavigation).WithMany(p => p.Movimiento)
                .HasForeignKey(d => d.IdCuenta)
                .HasConstraintName("movimiento_ibfk_1");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Movimiento)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("movimiento_ibfk_3");
        });

        modelBuilder.Entity<Presupuesto>(entity =>
        {
            entity.HasKey(e => e.IdPresupuesto).HasName("PRIMARY");

            entity.ToTable("presupuesto");

            entity.HasIndex(e => e.IdCategoria, "IdCategoria");

            entity.HasIndex(e => e.IdUsuario, "IdUsuario");

            entity.Property(e => e.MontoGastadoActual)
                .HasPrecision(15, 2)
                .HasDefaultValueSql("'0.00'");
            entity.Property(e => e.MontoLimite).HasPrecision(15, 2);
            entity.Property(e => e.NombrePresupuesto).HasMaxLength(100);
            entity.Property(e => e.PorcentajeAlerta).HasDefaultValueSql("'80'");

            entity.HasOne(d => d.IdCategoriaNavigation).WithMany(p => p.Presupuesto)
                .HasForeignKey(d => d.IdCategoria)
                .HasConstraintName("presupuesto_ibfk_2");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Presupuesto)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("presupuesto_ibfk_1");
        });

        modelBuilder.Entity<Suscripcion>(entity =>
        {
            entity.HasKey(e => e.IdSuscripcion).HasName("PRIMARY");

            entity.ToTable("suscripcion");

            entity.HasIndex(e => e.IdUsuario, "IdUsuario");

            entity.Property(e => e.Monto).HasPrecision(15, 2);
            entity.Property(e => e.NombreServicio).HasMaxLength(100);

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Suscripcion)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("suscripcion_ibfk_1");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PRIMARY");

            entity.ToTable("usuario");

            entity.HasIndex(e => e.Correo, "Correo").IsUnique();

            entity.HasIndex(e => e.NumeroDocumento, "NumeroDocumento").IsUnique();

            entity.Property(e => e.Apellidos).HasMaxLength(100);
            entity.Property(e => e.Clave).HasMaxLength(255);
            entity.Property(e => e.Correo).HasMaxLength(150);
            entity.Property(e => e.EstadoUsuario)
                .HasDefaultValueSql("'Activo'")
                .HasColumnType("enum('Activo','Inactivo')");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaUltimoAcceso).HasColumnType("datetime");
            entity.Property(e => e.NivelIngresos).HasPrecision(15, 2);
            entity.Property(e => e.Nombres).HasMaxLength(100);
            entity.Property(e => e.NumeroDocumento).HasMaxLength(20);
            entity.Property(e => e.Ocupacion).HasMaxLength(100);
            entity.Property(e => e.PrefijoPais)
                .HasMaxLength(5)
                .HasDefaultValueSql("'+57'");
            entity.Property(e => e.Rol)
                .HasDefaultValueSql("'Cliente'")
                .HasColumnType("enum('Admin','Cliente')");
            entity.Property(e => e.TipoDocumento)
                .HasDefaultValueSql("'CC'")
                .HasColumnType("enum('CC','TI','CE','PA','NIT')");
        });

        modelBuilder.Entity<VistaEstadoFinanciero>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vista_estado_financiero");

            entity.Property(e => e.Apellidos).HasMaxLength(100);
            entity.Property(e => e.IdUsuario).HasDefaultValueSql("'0'");
            entity.Property(e => e.Nombres).HasMaxLength(100);
            entity.Property(e => e.PatrimonioNeto)
                .HasPrecision(38, 2)
                .HasColumnName("Patrimonio_Neto");
            entity.Property(e => e.TotalActivos)
                .HasPrecision(37, 2)
                .HasColumnName("Total_Activos");
            entity.Property(e => e.TotalPasivos)
                .HasPrecision(37, 2)
                .HasColumnName("Total_Pasivos");
        });

        modelBuilder.Entity<VistaMovimientosDetallados>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vista_movimientos_detallados");

            entity.Property(e => e.Beneficiario).HasMaxLength(100);
            entity.Property(e => e.CuentaAfectada)
                .HasMaxLength(100)
                .HasColumnName("Cuenta_Afectada");
            entity.Property(e => e.Descripcion).HasMaxLength(255);
            entity.Property(e => e.FechaMovimiento)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.Monto).HasPrecision(15, 2);
            entity.Property(e => e.NombreCategoria).HasMaxLength(50);
            entity.Property(e => e.PeriodoMes)
                .HasMaxLength(7)
                .HasColumnName("Periodo_Mes");
            entity.Property(e => e.TipoOperacion).HasColumnType("enum('Ingreso','Gasto','Transferencia','Inversion')");
            entity.Property(e => e.UsuarioCompleto)
                .HasMaxLength(201)
                .HasColumnName("Usuario_Completo");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
