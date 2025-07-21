using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProyectoTallerBahena.Shared.Domain;

namespace TallerMecanicoBahena.App.Data
{
    public class TallerDbContext : DbContext
    {
        public TallerDbContext(DbContextOptions<TallerDbContext> options) : base(options) { }

        public DbSet<Cliente> Clientes => Set<Cliente>();
        public DbSet<Carro> Carros => Set<Carro>();
        public DbSet<Empleado> Empleados => Set<Empleado>();
        public DbSet<Servicio> Servicios => Set<Servicio>();
        public DbSet<Pago> Pagos => Set<Pago>();
        public DbSet<Producto> Productos => Set<Producto>();
        public DbSet<Marca> Marcas => Set<Marca>();
        public DbSet<Refaccionaria> Refaccionarias => Set<Refaccionaria>();
        public DbSet<ServicioProducto> ServicioProductos => Set<ServicioProducto>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Clave compuesta para ServicioProducto
            modelBuilder.Entity<ServicioProducto>()
                .HasKey(sp => new { sp.ServicioId, sp.ProductoId });

            // Relaciones de ServicioProducto
            modelBuilder.Entity<ServicioProducto>()
                .HasOne(sp => sp.Servicio)
                .WithMany(s => s.ServicioProductos)
                .HasForeignKey(sp => sp.ServicioId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ServicioProducto>()
                .HasOne(sp => sp.Producto)
                .WithMany(p => p.ServicioProductos)
                .HasForeignKey(sp => sp.ProductoId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relaciones entre Cliente y Carro
            modelBuilder.Entity<Carro>()
                .HasOne<Cliente>()
                .WithMany(c => c.Carros)
                .HasForeignKey(c => c.IdCliente)
                .OnDelete(DeleteBehavior.Cascade);

            // Relaciones entre Cliente y Servicio
            modelBuilder.Entity<Servicio>()
                .HasOne<Cliente>()
                .WithMany()
                .HasForeignKey(s => s.IdCliente)
                .OnDelete(DeleteBehavior.Cascade);

            // Relaciones entre Carro y Servicio
            modelBuilder.Entity<Servicio>()
                .HasOne<Carro>()
                .WithMany()
                .HasForeignKey(s => s.IdCarro)
                .OnDelete(DeleteBehavior.Cascade);

            // Relaciones entre Servicio y Pago
            modelBuilder.Entity<Pago>()
                .HasOne<Servicio>()
                .WithMany()
                .HasForeignKey(p => p.IdServicio)
                .OnDelete(DeleteBehavior.Cascade);

            // Relaciones de Producto con Marca y Refaccionaria
            modelBuilder.Entity<Producto>()
                .HasOne<Marca>()
                .WithMany()
                .HasForeignKey(p => p.IdMarca)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Producto>()
                .HasOne<Refaccionaria>()
                .WithMany()
                .HasForeignKey(p => p.IdRefaccionaria)
                .OnDelete(DeleteBehavior.Restrict); 
        }
    }
}
