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
    public class CarroService : ICarroService
    {
        private readonly ICarroRepository _carroRepository;

        public CarroService(ICarroRepository carroRepository)
        {
            _carroRepository = carroRepository;
        }

        public async Task<List<Carro>> ObtenerCarrosAsync()
        {
            return await _carroRepository.GetAllAsync();
        }

        public async Task<Carro?> ObtenerCarroPorIdAsync(int id)
        {
            return await _carroRepository.GetByIdAsync(id);
        }

        public async Task<List<Carro>> ObtenerCarrosPorClienteAsync(int clienteId)
        {
            return await _carroRepository.GetByClienteIdAsync(clienteId);
        }

        public async Task CrearCarroAsync(Carro carro)
        {
            await _carroRepository.AddAsync(carro);
        }

        public async Task ActualizarCarroAsync(Carro carro)
        {
            await _carroRepository.UpdateAsync(carro);
        }

        public async Task EliminarCarroAsync(int id)
        {
            await _carroRepository.DeleteAsync(id);
        }
    }
}
