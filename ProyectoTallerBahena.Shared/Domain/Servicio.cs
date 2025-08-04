using ProyectoTallerBahena.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.Shared.Domain
{
    public class Servicio
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public ServicioEnum? Tipo { get; set; }
        public EstatusEnum Estatus { get; set; }

        public DateOnly FechaAgendada { get; set; }
        public DateOnly FechaInicio { get; set; }
        public DateOnly FechaConclusion { get; set; }
        public DateOnly? ProximoServicio { get; set; }
        public DateOnly FechaEntrega { get; set; }

        public decimal PrecioServicio { get; set; }
        public decimal PrecioTotal { get; set; }
        public decimal? Adeudo { get; set; }

        public int? IdCliente { get; set; }
        public Cliente? Cliente { get; set; } = null!;

        public int? IdCarro { get; set; }
        public Carro? Carro { get; set; } = null!;

        public List<ServicioProducto>? ServicioProductos { get; set; } = new();
        public List<Pago>? Pagos { get; set; } = new();
        public List<Producto>? Productos { get; set; } = new();
    }
}

