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
    public class MarcaService : IMarcaService
    {
        private readonly IMarcaRepository _repo;

        public MarcaService(IMarcaRepository repo)
        {
            _repo = repo;
        }

        public Task<IEnumerable<Marca>> ObtenerMarcasAsync() => _repo.GetAllAsync();

        public Task<Marca?> ObtenerMarcaPorIdAsync(int id) => _repo.GetByIdAsync(id);

        public Task CrearMarcaAsync(Marca marca) => _repo.AddAsync(marca);

        public Task ActualizarMarcaAsync(Marca marca) => _repo.UpdateAsync(marca);

        public Task EliminarMarcaAsync(int id) => _repo.DeleteAsync(id);
    }
}

