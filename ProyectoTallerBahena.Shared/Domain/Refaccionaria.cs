using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.Shared.Domain
{
    public class Refaccionaria
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El Nombre es obligatorio")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "El nombre solo puede contener letras y espacios")]
        public string Nombre { get; set; }
        public string? Direccion { get; set; }
        [RegularExpression(@"^\d+$", ErrorMessage = "El teléfono solo puede contener números")]
        [MaxLength(10, ErrorMessage = "El número de teléfono debe contar con 10 dígitos"), MinLength(10, ErrorMessage = "El número de teléfono debe contar con 10 dígitos")]
        public string? Telefono { get; set; }

        public List<Producto>? Productos { get; set; } = new();
    }
}

