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
    public class ServicioProductoService : IServicioProductoService
    {
        private readonly IServicioProductoRepository _repo;

        public ServicioProductoService(IServicioProductoRepository repo)
        {
            _repo = repo;
        }

        public Task<List<ServicioProducto>> ObtenerTodosAsync() => _repo.GetAllAsync();

        public Task CrearAsync(ServicioProducto entity) => _repo.AddAsync(entity);

        public Task EliminarAsync(int servicioId, int productoId) => _repo.DeleteAsync(servicioId, productoId);
    }
}


