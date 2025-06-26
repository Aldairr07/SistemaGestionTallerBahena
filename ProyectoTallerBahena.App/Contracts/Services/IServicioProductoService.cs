using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProyectoTallerBahena.Shared.Domain;

namespace ProyectoTallerBahena.App.Contracts.Services
{
    public interface IServicioProductoService
    {
        Task<List<ServicioProducto>> ObtenerTodosAsync();
        Task CrearAsync(ServicioProducto entity);
        Task EliminarAsync(int servicioId, int productoId);
    }
}
