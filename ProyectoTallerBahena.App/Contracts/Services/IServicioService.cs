using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProyectoTallerBahena.Shared.Domain;

namespace ProyectoTallerBahena.App.Contracts.Services
{
    public interface IServicioService
    {
        Task<List<Servicio>> ObtenerServiciosAsync();
        Task<Servicio?> ObtenerServicioPorIdAsync(int id);
        Task CrearServicioAsync(Servicio servicio);
        Task ActualizarServicioAsync(Servicio servicio);
        Task EliminarServicioAsync(int id);
    }

}
