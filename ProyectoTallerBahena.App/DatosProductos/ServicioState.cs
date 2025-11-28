using ProyectoTallerBahena.Shared.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.App.Dto
{
    public class ServicioState
    {
        public Cliente? ClienteSeleccionado { get; set; }
        public Servicio ServicioActual { get; set; }
        public bool VieneDeSeleccionProductos { get; set; } = false;
        public void SetServicio(Servicio servicio)
        {
            ServicioActual = new Servicio
            {
                Id = servicio.Id,
                Nombre = servicio.Nombre,
                Descripcion = servicio.Descripcion,
                Tipo = servicio.Tipo,
                FechaInicio = servicio.FechaInicio,
                FechaConclusion = servicio.FechaConclusion,
                ProximoServicio = servicio.ProximoServicio,
                FechaEntrega = servicio.FechaEntrega,
                PrecioServicio = servicio.PrecioServicio,
                PrecioTotal = servicio.PrecioTotal,
                Adeudo = servicio.Adeudo,
                IdCliente = servicio.IdCliente,
                IdCarro = servicio.IdCarro,
                ServicioProductos = servicio.ServicioProductos
                    .Select(sp => new ServicioProducto
                    {
                        ServicioId = sp.ServicioId,
                        ProductoId = sp.ProductoId,
                        Cantidad = sp.Cantidad
                    }).ToList()
            };
        }

    }
}
