using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProyectoTallerBahena.Shared.Domain;

namespace ProyectoTallerBahena.App.Contracts.Services
{
    public interface IRefaccionariaService
    {
        Task<List<Refaccionaria>> ObtenerRefaccionariasAsync();
        Task<Refaccionaria?> ObtenerRefaccionariaPorIdAsync(int id);
        Task CrearRefaccionariaAsync(Refaccionaria refaccionaria);
        Task ActualizarRefaccionariaAsync(Refaccionaria refaccionaria);
        Task EliminarRefaccionariaAsync(int id);
    }
}
