using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.Shared.Domain
{
    public class Cliente
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        public string Telefono { get; set; }
        public string? Email { get; set; }
        public string? RFC { get; set; }
        public DateOnly? FechaNacimiento { get; set; }

        public List<Carro>? Carros { get; set; } = new();
        public List<Servicio>? Servicios { get; set; } = new();
        public List<Pago>? Pagos { get; set; } = new();
    }
}

