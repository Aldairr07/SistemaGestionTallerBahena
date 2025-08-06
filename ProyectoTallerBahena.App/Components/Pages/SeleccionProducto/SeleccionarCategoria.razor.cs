using Microsoft.AspNetCore.Components;
using ProyectoTallerBahena.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.App.Components.Pages.SeleccionProducto
{
    public partial class SeleccionarCategoria
    {
        [Inject]
        public NavigationManager NavigationManager { get; set; }
        protected void Seleccionarcategoria(CategoriaEnum categoria)
        {
            NavigationManager.NavigateTo($"/servicios/seleccionar-productos?categoria={(int)categoria}");
        }

        protected void Volver()
        {
            NavigationManager.NavigateTo("/agregarservicios");
        }

    }
}
