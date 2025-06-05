using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.Shared.Domain
{
    public class Piezas
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Marca { get; set; }
        public string NombreRefaccionaria { get; set; }
        public decimal Precio { get; set; }
    }
}
