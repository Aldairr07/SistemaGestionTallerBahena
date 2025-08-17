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
    public class ClienteRepository : IClienteRepository
    {
        private readonly TallerDbContext _context;

        public ClienteRepository(TallerDbContext context)
        {
            _context = context;
        }

        public async Task<List<Cliente>> GetAllAsync()
        {
            return await _context.Clientes.Include(c => c.Carros).ToListAsync();
        }

        public async Task<Cliente?> GetByIdAsync(int id)
        {
            return await _context.Clientes
                   .Include(c => c.Carros)
                   .Include(c => c.Servicios)
                   .Include(c => c.Pagos)
                   .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Cliente>AddAsync(Cliente cliente)
        {
            var addcli = _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
            return addcli.Entity;

        }

        public async Task UpdateAsync(Cliente cliente)
        {
           _context.Clientes.Update(cliente);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente != null)
            {
                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();
            }
        }
    }
}