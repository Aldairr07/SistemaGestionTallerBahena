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
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository _repo;

        public ProductoService(IProductoRepository repo)
        {
            _repo = repo;
        }

        public Task<List<Producto>> ObtenerProductosAsync() => _repo.GetAllAsync();

        public Task<Producto?> ObtenerProductoPorIdAsync(int id) => _repo.GetByIdAsync(id);

        public Task CrearProductoAsync(Producto producto) => _repo.AddAsync(producto);

        public Task ActualizarProductoAsync(Producto producto) => _repo.UpdateAsync(producto);

        public Task EliminarProductoAsync(int id) => _repo.DeleteAsync(id);
    }
}
