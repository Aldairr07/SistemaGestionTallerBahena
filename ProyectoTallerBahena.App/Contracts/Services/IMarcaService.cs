using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProyectoTallerBahena.Shared.Domain;

namespace ProyectoTallerBahena.App.Contracts.Services
{
    public interface IMarcaService
    {
        Task<IEnumerable<Marca>> ObtenerMarcasAsync();
        Task<Marca?> ObtenerMarcaPorIdAsync(int id);
        Task CrearMarcaAsync(Marca marca);
        Task ActualizarMarcaAsync(Marca marca);
        Task EliminarMarcaAsync(int id);
    }
}
