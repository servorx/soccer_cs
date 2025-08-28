using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mysqlx.Crud;
using soccer_cs.src.modules.estadistica_equipo.domain.models;

namespace soccer_cs.src.shared.configurations;
public class EstadisticaEquipoConfig : IEntityTypeConfiguration<EstadisticaEquipo>
{
  public void Configure(EntityTypeBuilder<EstadisticaEquipo> builder)
  {
    // definicion de la tabla
    builder.ToTable("estadistica_equipo");

    // definicion del id y el autoincrement
    builder.HasKey(eq => eq.Id);
    builder.Property(eq => eq.Id).ValueGeneratedOnAdd();

    // definir las columnas de la tabla
    builder.Property(eq => eq.PartidosGanados).IsRequired().HasColumnName("partidos_ganados");
    builder.Property(eq => eq.PartidosEmpatados).IsRequired().HasColumnName("partidos_empatados");
    builder.Property(eq => eq.PartidosPerdidos).IsRequired().HasColumnName("partidos_perdidos");
    builder.Property(eq => eq.GolesAFavor).IsRequired().HasColumnName("goles_a_favor");
    builder.Property(eq => eq.GolesEnContra).IsRequired().HasColumnName("goles_en_contra");
    builder.Property(eq => eq.FechaCreacion).IsRequired().HasColumnType("TIMESTAMP").HasColumnName("fecha_creacion");

    // foreign keys
    builder.HasOne(eq => eq.Equipo)
        .WithMany(eq => eq.EstadisticaEquipos)
        .HasForeignKey(eq => eq.IdEquipo)
        .OnDelete(DeleteBehavior.Cascade);
  }
}
