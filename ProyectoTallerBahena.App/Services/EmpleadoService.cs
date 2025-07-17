using ProyectoTallerBahena.Shared.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProyectoTallerBahena.App.Contracts.Repositories;
using ProyectoTallerBahena.App.Contracts.Services;

namespace ProyectoTallerBahena.App.Services
{
    public class EmpleadoService : IEmpleadoService
    {
        private readonly IEmpleadoRepository _repo;

        public EmpleadoService(IEmpleadoRepository repo)
        {
            _repo = repo;
        }

        public Task<List<Empleado>> ObtenerEmpleadosAsync() => _repo.GetAllAsync();

        public Task<Empleado?> ObtenerEmpleadoPorIdAsync(int id) => _repo.GetByIdAsync(id);

        public Task CrearEmpleadoAsync(Empleado empleado) => _repo.AddAsync(empleado);

        public Task ActualizarEmpleadoAsync(Empleado empleado) => _repo.UpdateAsync(empleado);

        public Task EliminarEmpleadoAsync(int id) => _repo.DeleteAsync(id);
    }
}
