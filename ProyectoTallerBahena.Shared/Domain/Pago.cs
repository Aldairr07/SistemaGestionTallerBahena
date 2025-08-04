using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.Shared.Domain
{
    public class Pago
    {
        public int Id { get; set; }
        public decimal Monto { get; set; }
        public decimal? Anticipo { get; set; }
        public DateOnly FechaPago { get; set; }
        public int? IdServicio { get; set; }
        public Servicio? Servicio { get; set; } = null!;
        public int? IdCliente { get; set; }
        public Cliente? Cliente { get; set; } = null!;
    }
}

