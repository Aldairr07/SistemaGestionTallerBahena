using ProyectoTallerBahena.Shared.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.Shared.Domain
{
    public class Producto
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El Nombre es obligatorio")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "El nombre solo puede contener letras y espacios")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "La Categoria es obligatoria")]
        public CategoriaEnum Categoria { get; set; }
        [Required(ErrorMessage = "El Precio es obligatorio")]
        public decimal Precio { get; set; }
        public int? IdMarca { get; set; }
        public Marca? Marca { get; set; } = null!;

        public int? IdRefaccionaria { get; set; }
        public Refaccionaria? Refaccionaria { get; set; } = null!;

        public List<ServicioProducto>? ServicioProductos { get; set; } = new();
    }
}

