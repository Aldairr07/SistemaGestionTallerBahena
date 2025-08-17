using ProyectoTallerBahena.App.Contracts.Repositories;
using ProyectoTallerBahena.Shared.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TallerMecanicoBahena.App.Data;
using Microsoft.EntityFrameworkCore;

namespace ProyectoTallerBahena.App.Repositories
{
    public class ServicioRepository : IServicioRepository
    {
        private readonly TallerDbContext _context;
        public ServicioRepository(TallerDbContext context) => _context = context;

        public async Task<List<Servicio>> GetAllAsync()
        {
            var servicios = await _context.Servicios
                .Include(s => s.ServicioProductos).ThenInclude(sp => sp.Producto)
                .Include(s => s.Pagos).
                Include(s => s.Cliente)
                .Include(s => s.Carro)
                .ToListAsync();

            foreach (var servicio in servicios)
            {
                // Total = PrecioServicio + suma de productos
                decimal totalProductos = servicio.ServicioProductos?.Sum(sp => sp.Producto.Precio * sp.Cantidad) ?? 0;
                servicio.PrecioTotal = servicio.PrecioServicio + totalProductos;

                // Adeudo = Total - anticipos
                decimal anticipos = servicio.Pagos?.Sum(p => p.Anticipo) ?? 0;
                servicio.Adeudo = servicio.PrecioTotal - anticipos;
            }

            return servicios;
        }
        public async Task<Servicio?> GetByIdAsync(int id)
        {
            var servicio = await _context.Servicios
                .Include(s => s.ServicioProductos).ThenInclude(sp => sp.Producto)
                .Include(s => s.Pagos)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (servicio != null)
            {
                decimal totalProductos = servicio.ServicioProductos?.Sum(sp => sp.Producto.Precio * sp.Cantidad) ?? 0;
                servicio.PrecioTotal = servicio.PrecioServicio + totalProductos;

                decimal anticipos = servicio.Pagos?.Sum(p => p.Anticipo) ?? 0;
                servicio.Adeudo = servicio.PrecioTotal - anticipos;
            }

            return servicio;
        }
        public async Task AddAsync(Servicio servicio) { _context.Servicios.Add(servicio); await _context.SaveChangesAsync(); }
        public async Task UpdateAsync(Servicio servicio)
        {
            var servicioExistente = await _context.Servicios
                  .Include(s => s.ServicioProductos)
                  .FirstOrDefaultAsync(s => s.Id == servicio.Id);

            if (servicioExistente == null)
                throw new Exception("Servicio no encontrado");

            // Actualizar propiedades simples
            servicioExistente.Nombre = servicio.Nombre;
            servicioExistente.Descripcion = servicio.Descripcion;
            servicioExistente.Tipo = servicio.Tipo;
            servicioExistente.FechaInicio = servicio.FechaInicio;
            servicioExistente.FechaConclusion = servicio.FechaConclusion;
            servicioExistente.ProximoServicio = servicio.ProximoServicio;
            servicioExistente.FechaEntrega = servicio.FechaEntrega;
            servicioExistente.PrecioServicio = servicio.PrecioServicio;
            servicioExistente.PrecioTotal = servicio.PrecioTotal;
            servicioExistente.Adeudo = servicio.Adeudo;
            servicioExistente.IdCliente = servicio.IdCliente;
            servicioExistente.IdCarro = servicio.IdCarro;

            // Sincronizar productos
            // Eliminar los que ya no están
            servicioExistente.ServicioProductos
                .RemoveAll(sp => !servicio.ServicioProductos.Any(x => x.ProductoId == sp.ProductoId));

            // Agregar o actualizar
            foreach (var sp in servicio.ServicioProductos)
            {
                var existente = servicioExistente.ServicioProductos
                    .FirstOrDefault(x => x.ProductoId == sp.ProductoId);

                if (existente == null)
                {
                    servicioExistente.ServicioProductos.Add(new ServicioProducto
                    {
                        ServicioId = servicio.Id,
                        ProductoId = sp.ProductoId,
                        Cantidad = sp.Cantidad
                    });
                }
                else
                {
                    existente.Cantidad = sp.Cantidad;
                }
            }

            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Servicios.FindAsync(id);
            if (entity is not null)
            {
                _context.Servicios.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
