using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.Shared.Domain
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string? Email { get; set; }
        public string? RFC { get; set; }
        public DateOnly? FechaNacimiento { get; set; }

        public List<Carro>? Carros { get; set; } = new();
        public List<Servicio>? Servicios { get; set; } = new();
        public List<Pago>? Pagos { get; set; } = new();
    }
}

