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
    public class EmpleadoRepository : IEmpleadoRepository
    {
        private readonly TallerDbContext _context;
        public EmpleadoRepository(TallerDbContext context) => _context = context;

        public async Task<List<Empleado>> GetAllAsync() => await _context.Empleados.ToListAsync();
        public async Task<Empleado?> GetByIdAsync(int id) => await _context.Empleados.FindAsync(id);
        public async Task AddAsync(Empleado empleado) { _context.Empleados.Add(empleado); await _context.SaveChangesAsync(); }
        public async Task UpdateAsync(Empleado empleado) { _context.Empleados.Update(empleado); await _context.SaveChangesAsync(); }
        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Empleados.FindAsync(id);
            if (entity is not null)
            {
                _context.Empleados.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
