using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProyectoTallerBahena.Shared.Domain;

namespace ProyectoTallerBahena.App.Contracts.Services
{
    public interface IEmpleadoService
    {
        Task<List<Empleado>> ObtenerEmpleadosAsync();
        Task<Empleado?> ObtenerEmpleadoPorIdAsync(int id);
        Task CrearEmpleadoAsync(Empleado empleado);
        Task ActualizarEmpleadoAsync(Empleado empleado);
        Task EliminarEmpleadoAsync(int id);
    }

}
