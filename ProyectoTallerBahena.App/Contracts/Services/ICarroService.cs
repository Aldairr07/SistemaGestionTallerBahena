using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProyectoTallerBahena.Shared.Domain;

public interface ICarroService
{
    Task<List<Carro>> ObtenerCarrosAsync();
    Task<Carro?> ObtenerCarroPorIdAsync(int id);
    Task<List<Carro>> ObtenerCarrosPorClienteAsync(int clienteId);
    Task CrearCarroAsync(Carro carro);
    Task ActualizarCarroAsync(Carro carro);
    Task EliminarCarroAsync(int id);
}
