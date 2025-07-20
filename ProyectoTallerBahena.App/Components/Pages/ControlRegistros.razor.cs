using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.App.Components.Pages
{
    public partial class ControlRegistros
    {
        [Inject]
        protected NavigationManager Nav { get; set; } = default!;

        protected List<MenuItem> MenuItems = new()
        {
            new MenuItem("Clientes", "/clientes", "images/clientes.png"),
            new MenuItem("Pagos", "/pagos", "images/pagos.png"),
            new MenuItem("Servicios", "/servicios", "images/servicios.png"),
            new MenuItem("Marcas", "/marcas", "images/marcas.png"),
            new MenuItem("Refaccionarias", "/refaccionarias", "images/refaccionarias.png"),
            new MenuItem("Productos", "/productos", "images/productos.png"),
            new MenuItem("Empleados", "/empleados", "images/empleados.png"),
        };

        protected class MenuItem
        {
            public string Nombre { get; }
            public string Url { get; }
            public string Imagen { get; }

            public MenuItem(string nombre, string url, string imagen)
            {
                Nombre = nombre;
                Url = url;
                Imagen = imagen;
            }
        }
    }
}
