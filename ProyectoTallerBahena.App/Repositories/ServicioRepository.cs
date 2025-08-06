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

        public async Task<List<Servicio>> GetAllAsync() => await _context.Servicios.Include(s => s.Productos).ToListAsync();
        public async Task<Servicio?> GetByIdAsync(int id) => await _context.Servicios.Include(s => s.ServicioProductos).ThenInclude(sp => sp.Producto).Include(s => s.Cliente).Include(s => s.Pagos).Include(s => s.Carro).FirstOrDefaultAsync(s => s.Id == id);
        public async Task AddAsync(Servicio servicio) { _context.Servicios.Add(servicio); await _context.SaveChangesAsync(); }
        public async Task UpdateAsync(Servicio servicio) { _context.Servicios.Update(servicio); await _context.SaveChangesAsync(); }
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
