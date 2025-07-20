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
    public class MarcaRepository : IMarcaRepository
    {
        private readonly TallerDbContext _context;
        public MarcaRepository(TallerDbContext context) => _context = context;

        public async Task<IEnumerable<Marca>> GetAllAsync() => await _context.Marcas.ToListAsync();
        public async Task<Marca?> GetByIdAsync(int id) => await _context.Marcas.FindAsync(id);
        public async Task AddAsync(Marca marca) { _context.Marcas.Add(marca); await _context.SaveChangesAsync(); }
        public async Task UpdateAsync(Marca marca) { _context.Marcas.Update(marca); await _context.SaveChangesAsync(); }
        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Marcas.FindAsync(id);
            if (entity is not null)
            {
                _context.Marcas.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
