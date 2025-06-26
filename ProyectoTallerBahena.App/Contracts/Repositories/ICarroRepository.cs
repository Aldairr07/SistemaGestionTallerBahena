using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProyectoTallerBahena.Shared.Domain;

namespace ProyectoTallerBahena.App.Contracts.Repositories
{
    public interface ICarroRepository
    {
        Task<List<Carro>> GetAllAsync();
        Task<Carro?> GetByIdAsync(int id);
        Task<List<Carro>> GetByClienteIdAsync(int clienteId);
        Task AddAsync(Carro carro);
        Task UpdateAsync(Carro carro);
        Task DeleteAsync(int id);
    }
}