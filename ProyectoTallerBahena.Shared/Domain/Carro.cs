using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.Shared.Domain
{
    public class Carro
    {
        public int Id { get; set; }
        public int? IdCliente { get; set; }
        public Cliente? Cliente { get; set; } = null!;
        public string Modelo { get; set; }
        public int? Año { get; set; }
        public string Marca { get; set; }

        public List<Servicio>? Servicios { get; set; } = new();
    }
}
