using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProyectoTallerBahena.Shared.Domain;

namespace ProyectoTallerBahena.App.Contracts.Services
{
    public interface IPagoService
    {
        Task<List<Pago>> ObtenerPagosAsync();
        Task<Pago?> ObtenerPagoPorIdAsync(int id);
        Task CrearPagoAsync(Pago pago);
        Task ActualizarPagoAsync(Pago pago);
        Task EliminarPagoAsync(int id);
    }
}
