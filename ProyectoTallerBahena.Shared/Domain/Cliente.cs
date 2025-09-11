using ProyectoTallerBahena.Shared.Validators;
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
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "El nombre solo puede contener letras y espacios")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [RegularExpression(@"^\d+$", ErrorMessage = "El teléfono solo puede contener números")]
        [MaxLength(10, ErrorMessage = "El número de teléfono debe contar con 10 dígitos"), MinLength(10, ErrorMessage = "El número de teléfono debe contar con 10 dígitos")]
        public string Telefono { get; set; }
        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        [CustomEmailDomain(new string[] { "gmail.com", "hotmail.com", "outlook.com", "yahoo.com" })]
        public string? Email { get; set; }
        [RegularExpression(@"^[A-ZÑ&]{3,4}\d{6}[A-Z0-9]{3}$", ErrorMessage = "RFC inválido")]
        public string? RFC { get; set; }
        public DateOnly? FechaNacimiento { get; set; }

        public List<Carro>? Carros { get; set; } = new();
        public List<Servicio>? Servicios { get; set; } = new();
        public List<Pago>? Pagos { get; set; } = new();
    }
}

