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
    public class ServicioProductoRepository : IServicioProductoRepository
    {
        private readonly TallerDbContext _context;
        public ServicioProductoRepository(TallerDbContext context) => _context = context;

        public async Task<List<ServicioProducto>> GetAllAsync() => await _context.ServicioProductos.ToListAsync();
        public async Task AddAsync(ServicioProducto entity) { _context.ServicioProductos.Add(entity); await _context.SaveChangesAsync(); }
        public async Task DeleteAsync(int servicioId, int productoId)
        {
            var entity = await _context.ServicioProductos.FindAsync(servicioId, productoId);
            if (entity is not null)
            {
                _context.ServicioProductos.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
