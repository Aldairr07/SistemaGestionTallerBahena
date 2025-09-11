using ProyectoTallerBahena.Shared.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.Shared.Domain
{
    public class Servicio
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El Nombre es obligatorio")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "El nombre solo puede contener letras y espacios")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "La Dirección es obligatoria")]
        public string Descripcion { get; set; }
        public ServicioEnum? Tipo { get; set; }
        [Required(ErrorMessage = "El Estatus es obligatorio")]
        public EstatusEnum Estatus { get; set; }
        [Required(ErrorMessage = "La Fecha Agendada es obligatoria")]
        public DateOnly FechaAgendada { get; set; }
        [Required(ErrorMessage = "La Fecha de inicio es obligatoria")]
        public DateOnly FechaInicio { get; set; }
        [Required(ErrorMessage = "La Fecha de conclusión es obligatoria")]
        public DateOnly FechaConclusion { get; set; }
        public DateOnly? ProximoServicio { get; set; }
        [Required(ErrorMessage = "La Fecha de entrega es obligatoria")]
        public DateOnly FechaEntrega { get; set; }
        [Required(ErrorMessage = "El Precio del servicio es obligatorio")]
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

