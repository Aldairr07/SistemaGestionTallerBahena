using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProyectoTallerBahena.Shared.Domain;

namespace ProyectoTallerBahena.App.Contracts.Repositories
{
    public interface IRefaccionariaRepository
    {
        Task<List<Refaccionaria>> GetAllAsync();
        Task<Refaccionaria?> GetByIdAsync(int id);
        Task AddAsync(Refaccionaria refaccionaria);
        Task UpdateAsync(Refaccionaria refaccionaria);
        Task DeleteAsync(int id);
    }
}