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
    public class RefaccionariaService : IRefaccionariaService
    {
        private readonly IRefaccionariaRepository _repo;

        public RefaccionariaService(IRefaccionariaRepository repo)
        {
            _repo = repo;
        }

        public Task<List<Refaccionaria>> ObtenerRefaccionariasAsync() => _repo.GetAllAsync();

        public Task<Refaccionaria?> ObtenerRefaccionariaPorIdAsync(int id) => _repo.GetByIdAsync(id);

        public Task CrearRefaccionariaAsync(Refaccionaria refaccionaria) => _repo.AddAsync(refaccionaria);

        public Task ActualizarRefaccionariaAsync(Refaccionaria refaccionaria) => _repo.UpdateAsync(refaccionaria);

        public Task EliminarRefaccionariaAsync(int id) => _repo.DeleteAsync(id);
    }
}

