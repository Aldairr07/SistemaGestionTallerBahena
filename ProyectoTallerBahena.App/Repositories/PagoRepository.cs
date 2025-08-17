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
    public class PagoRepository : IPagoRepository
    {
        private readonly TallerDbContext _context;
        public PagoRepository(TallerDbContext context) => _context = context;

        public async Task<List<Pago>> GetAllAsync() => await _context.Pagos.Include(p => p.Cliente)
        .ToListAsync();
        public async Task<Pago?> GetByIdAsync(int id) => await _context.Pagos.Include(p => p.Cliente).Include(p => p.Servicio).FirstOrDefaultAsync(p => p.Id == id);
        public async Task AddAsync(Pago pago) { _context.Pagos.Add(pago); await _context.SaveChangesAsync(); }
        public async Task UpdateAsync(Pago pago) { _context.Pagos.Update(pago); await _context.SaveChangesAsync(); }
        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Pagos.FindAsync(id);
            if (entity is not null)
            {
                _context.Pagos.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
