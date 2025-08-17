using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProyectoTallerBahena.App.Contracts.Repositories;
using ProyectoTallerBahena.Shared.Domain;
using TallerMecanicoBahena.App.Data;

namespace ProyectoTallerBahena.App.Repositories
{
    public class CarroRepository : ICarroRepository
    {
        private readonly TallerDbContext _context;

        public CarroRepository(TallerDbContext context)
        {
            _context = context;
        }

        public async Task<List<Carro>> GetAllAsync()
        {
            return await _context.Carros.Include(c => c.Cliente).ToListAsync();
        }

        public async Task<Carro?> GetByIdAsync(int id)
        {
            return await _context.Carros.Include(c => c.Cliente)
                .Include(c => c.Servicios)
                .FirstOrDefaultAsync(c => c.Id == id);

        }

        public async Task<List<Carro>> GetByClienteIdAsync(int clienteId)
        {
            return await _context.Carros.Where(c => c.IdCliente == clienteId).ToListAsync();
        }

        public async Task AddAsync(Carro carro)
        {
            _context.Carros.Add(carro);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Carro carro)
        {
            _context.Carros.Update(carro);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var carro = await _context.Carros.FindAsync(id);
            if (carro != null)
            {
                _context.Carros.Remove(carro);
                await _context.SaveChangesAsync();
            }
        }
    }
}
