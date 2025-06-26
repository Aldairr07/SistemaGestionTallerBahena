using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProyectoTallerBahena.Shared.Domain;

namespace ProyectoTallerBahena.App.Contracts.Repositories
{
    public interface IServicioProductoRepository
    {
        Task<List<ServicioProducto>> GetAllAsync();
        Task AddAsync(ServicioProducto entity);
        Task DeleteAsync(int servicioId, int productoId);
    }
}