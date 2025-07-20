using ProyectoTallerBahena.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.Shared.Domain
{
    public class Empleado
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public DateOnly? FechaNacimiento { get; set; }
        public GeneroEnum Sexo { get; set; }
    }
}

