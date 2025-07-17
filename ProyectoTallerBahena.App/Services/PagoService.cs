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
    public class PagoService : IPagoService
    {
        private readonly IPagoRepository _repo;

        public PagoService(IPagoRepository repo)
        {
            _repo = repo;
        }

        public Task<List<Pago>> ObtenerPagosAsync() => _repo.GetAllAsync();

        public Task<Pago?> ObtenerPagoPorIdAsync(int id) => _repo.GetByIdAsync(id);

        public Task CrearPagoAsync(Pago pago) => _repo.AddAsync(pago);

        public Task ActualizarPagoAsync(Pago pago) => _repo.UpdateAsync(pago);

        public Task EliminarPagoAsync(int id) => _repo.DeleteAsync(id);
    }
}
