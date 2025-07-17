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
    public class RefaccionariaRepository : IRefaccionariaRepository
    {
        private readonly TallerDbContext _context;
        public RefaccionariaRepository(TallerDbContext context) => _context = context;

        public async Task<List<Refaccionaria>> GetAllAsync() => await _context.Refaccionarias.ToListAsync();
        public async Task<Refaccionaria?> GetByIdAsync(int id) => await _context.Refaccionarias.FindAsync(id);
        public async Task AddAsync(Refaccionaria entity) { _context.Refaccionarias.Add(entity); await _context.SaveChangesAsync(); }
        public async Task UpdateAsync(Refaccionaria entity) { _context.Refaccionarias.Update(entity); await _context.SaveChangesAsync(); }
        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Refaccionarias.FindAsync(id);
            if (entity is not null)
            {
                _context.Refaccionarias.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
