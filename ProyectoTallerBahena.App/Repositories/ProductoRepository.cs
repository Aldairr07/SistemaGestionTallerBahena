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
    public class ProductoRepository : IProductoRepository
    {
        private readonly TallerDbContext _context;
        public ProductoRepository(TallerDbContext context) => _context = context;

        public async Task<List<Producto>> GetAllAsync() => await _context.Productos.Include(p => p.Marca).ToListAsync();
        public async Task<Producto?> GetByIdAsync(int id) => await _context.Productos.Include(p => p.Marca).Include(p => p.Refaccionaria).FirstOrDefaultAsync(p => p.Id == id);
        public async Task AddAsync(Producto producto) { _context.Productos.Add(producto); await _context.SaveChangesAsync(); }
        public async Task UpdateAsync(Producto producto) { _context.Productos.Update(producto); await _context.SaveChangesAsync(); }
        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Productos.FindAsync(id);
            if (entity is not null)
            {
                _context.Productos.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
