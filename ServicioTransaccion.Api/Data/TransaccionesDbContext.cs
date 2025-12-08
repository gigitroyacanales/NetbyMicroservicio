using Microsoft.EntityFrameworkCore;
using ServicioTransaccion.Api.Models;

namespace ServicioTransaccion.Api.Data
{
    public class TransaccionesDbContext : DbContext
    {
        public TransaccionesDbContext(DbContextOptions<TransaccionesDbContext> options) : base(options) { }

        public DbSet<Transacciones> Transacciones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Transacciones>(entity =>
            {
                entity.ToTable("Transacciones");
                entity.HasKey(e => e.ID);
                entity.Property(e => e.Fecha).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.TipoTransaccion).HasMaxLength(10).IsRequired();
                entity.Property(e => e.Cantidad).IsRequired();
                entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(10,2)");
                entity.Property(e => e.PrecioTotal).HasColumnType("decimal(10,2)");
                entity.Property(e => e.Detalle).HasMaxLength(500);                
                entity.HasIndex(e => e.ProductoId); // Producto
            });
        }
    }
}
