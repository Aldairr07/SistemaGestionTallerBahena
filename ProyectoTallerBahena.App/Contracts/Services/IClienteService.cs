using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProyectoTallerBahena.Shared.Domain;

namespace ProyectoTallerBahena.App.Contracts.Services
{
    public interface IClienteService
    {
        Task<List<Cliente>> ObtenerClientesAsync();
        Task<Cliente?> ObtenerClientePorIdAsync(int id);
        Task <Cliente>CrearClienteAsync(Cliente cliente);
        Task ActualizarClienteAsync(Cliente cliente);
        Task EliminarClienteAsync(int id);
    }
}