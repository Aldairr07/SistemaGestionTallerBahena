using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.Shared.Validators
{
    public class CustomEmailDomainAttribute : ValidationAttribute
    {
        private readonly string[] _allowedDomains;

        public CustomEmailDomainAttribute(string[] allowedDomains)
        {
            _allowedDomains = allowedDomains;
            ErrorMessage = $"El correo debe ser de uno de los siguientes dominios en minúsculas: {string.Join(", ", allowedDomains)}";
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            //Permitir nulos o vacíos (no validar en este caso)
            if (value is null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return ValidationResult.Success!;
            }

            if (value is string email && email.Contains("@"))
            {
                var parts = email.Split('@');
                if (parts.Length != 2)
                {
                    return new ValidationResult("Correo inválido");
                }

                var domain = parts[1]; // parte después del @

                // Si contiene mayúsculas, marcar error
                if (domain.Any(char.IsUpper))
                {
                    return new ValidationResult("El dominio del correo debe estar en minúsculas (ejemplo: @gmail.com)");
                }

                // Validar que el dominio esté en la lista
                if (_allowedDomains.Contains(domain))
                {
                    return ValidationResult.Success!;
                }

                return new ValidationResult(ErrorMessage);
            }

            return new ValidationResult("Correo inválido");
        }
    }
}
