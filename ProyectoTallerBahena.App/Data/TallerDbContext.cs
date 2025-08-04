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

            // Cliente y Carro
            modelBuilder.Entity<Carro>()
                .HasOne(c => c.Cliente)
                .WithMany(c => c.Carros)
                .HasForeignKey(c => c.IdCliente)
                .OnDelete(DeleteBehavior.Cascade);

            // Cliente y Servicio
            modelBuilder.Entity<Servicio>()
                .HasOne(s => s.Cliente)
                .WithMany(c => c.Servicios)
                .HasForeignKey(s => s.IdCliente)
                .OnDelete(DeleteBehavior.Cascade);

            // Carro y Servicio
            modelBuilder.Entity<Servicio>()
                .HasOne(s => s.Carro)
                .WithMany(c => c.Servicios)
                .HasForeignKey(s => s.IdCarro)
                .OnDelete(DeleteBehavior.Cascade);

            // Pago con Cliente y Servicio
            modelBuilder.Entity<Pago>()
                .HasOne(p => p.Cliente)
                .WithMany(c => c.Pagos)
                .HasForeignKey(p => p.IdCliente)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Pago>()
                .HasOne(p => p.Servicio)
                .WithMany(s => s.Pagos)
                .HasForeignKey(p => p.IdServicio)
                .OnDelete(DeleteBehavior.Cascade);

            // Producto con Marca y Refaccionaria
            modelBuilder.Entity<Producto>()
                .HasOne(p => p.Marca)
                .WithMany(m => m.Productos)
                .HasForeignKey(p => p.IdMarca)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Producto>()
                .HasOne(p => p.Refaccionaria)
                .WithMany(r => r.Productos)
                .HasForeignKey(p => p.IdRefaccionaria)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
