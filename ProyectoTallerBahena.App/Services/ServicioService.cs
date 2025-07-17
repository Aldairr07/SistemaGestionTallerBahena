using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProyectoTallerBahena.App.Contracts.Repositories;
using ProyectoTallerBahena.App.Contracts.Services;
using ProyectoTallerBahena.Shared.Domain;

namespace ProyectoTallerBahena.App.Services
{
    public class ServicioService : IServicioService
    {
        private readonly IServicioRepository _repo;

        public ServicioService(IServicioRepository repo)
        {
            _repo = repo;
        }

        public Task<List<Servicio>> ObtenerServiciosAsync() => _repo.GetAllAsync();

        public Task<Servicio?> ObtenerServicioPorIdAsync(int id) => _repo.GetByIdAsync(id);

        public Task CrearServicioAsync(Servicio servicio) => _repo.AddAsync(servicio);

        public Task ActualizarServicioAsync(Servicio servicio) => _repo.UpdateAsync(servicio);

        public Task EliminarServicioAsync(int id) => _repo.DeleteAsync(id);
    }
}
