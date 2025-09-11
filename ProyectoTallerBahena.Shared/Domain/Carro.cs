using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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
        [Required(ErrorMessage = "El Model es obligatorio")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "El nombre solo puede contener letras y espacios")]
        public string Modelo { get; set; }
        public int? Año { get; set; }
        [Required(ErrorMessage = "La Marca es obligatoria")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "El nombre solo puede contener letras y espacios")]
        public string Marca { get; set; }

        public List<Servicio>? Servicios { get; set; } = new();
    }
}
