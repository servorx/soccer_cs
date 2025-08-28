using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using soccer_cs.src.modules.domain.models;

namespace soccer_cssoccer_cs.src.shared.configurations;

public class TransferenciaConfig : IEntityTypeConfiguration<Transferencia>
{
  public void Configure(EntityTypeBuilder<Transferencia> builder)
    {
    // creacion de la tabla
    builder.ToTable("transferencia");

    // creacion de la llave primaria
    builder.HasKey(t => t.Id);
    builder.Property(t => t.Id).ValueGeneratedOnAdd();

    // creacion de la columnas
    builder.Property(t => t.IdJugador).IsRequired().HasColumnName("id_jugador");
    builder.Property(t => t.IdEquipoOrigen).IsRequired().HasColumnName("id_equipo_origen");
    builder.Property(t => t.IdEquipoDestino).IsRequired().HasColumnName("id_equipo_destino");
    builder.Property(t => t.TipoTransferencia).IsRequired().HasMaxLength(120).HasColumnName("tipo_transferencia");
    builder.Property(t => t.ValorTransferencia).IsRequired().HasColumnType("decimal(12,2)").HasColumnName("valor_transferencia");
    builder.Property(t => t.FechaTransferencia).IsRequired().HasColumnName("fecha_transferencia");

    // Relación con Jugador
    builder.HasOne(t => t.Jugador)
        .WithMany(j => j.Transferencias)
        .HasForeignKey(t => t.IdJugador)
        .OnDelete(DeleteBehavior.Restrict);

    // EquipoOrigen
    builder.HasOne(t => t.EquipoOrigen)
        .WithMany(e => e.TransferenciasOrigen)
        .HasForeignKey(t => t.IdEquipoOrigen)
        .OnDelete(DeleteBehavior.Restrict);

    // Relación con Equipo Destino
    builder.HasOne(t => t.EquipoDestino)
        .WithMany(e => e.TransferenciasDestino)
        .HasForeignKey(t => t.IdEquipoDestino)
        .OnDelete(DeleteBehavior.Restrict);
  }
}
