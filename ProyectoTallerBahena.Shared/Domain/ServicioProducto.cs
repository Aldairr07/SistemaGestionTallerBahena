using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.Shared.Domain
{
    public class ServicioProducto
    {
        public int? ServicioId { get; set; }
        public Servicio? Servicio { get; set; } = null!;

        public int? ProductoId { get; set; }
        public Producto? Producto { get; set; } = null!;

        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
    }
}

