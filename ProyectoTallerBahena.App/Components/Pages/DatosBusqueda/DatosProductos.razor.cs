using Microsoft.AspNetCore.Components;
using ProyectoTallerBahena.App.Contracts.Services;
using ProyectoTallerBahena.Shared.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.App.Components.Pages.DatosBusqueda
{
    public partial class DatosProductos
    {
        [Parameter]
        public int Id { get; set; }

        [Inject]
        public IProductoService ProductoService { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }
        protected Producto Producto { get; set; }
        protected override async Task OnInitializedAsync()
        {
            Producto = await ProductoService.ObtenerProductoPorIdAsync(Id);
        }

        protected void Volver()
        {
            Navigation.NavigateTo("/productos");
        }
        protected async Task Eliminar()
        {
            await ProductoService.EliminarProductoAsync(Id);
            Navigation.NavigateTo("/productos");
        }

    }
}
