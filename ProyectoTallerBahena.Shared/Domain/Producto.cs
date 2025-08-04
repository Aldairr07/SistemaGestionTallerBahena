using ProyectoTallerBahena.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.Shared.Domain
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public CategoriaEnum Categoria { get; set; }
        public decimal Precio { get; set; }

        public int? IdMarca { get; set; }
        public Marca? Marca { get; set; } = null!;

        public int? IdRefaccionaria { get; set; }
        public Refaccionaria? Refaccionaria { get; set; } = null!;

        public List<ServicioProducto>? ServicioProductos { get; set; } = new();
    }
}

