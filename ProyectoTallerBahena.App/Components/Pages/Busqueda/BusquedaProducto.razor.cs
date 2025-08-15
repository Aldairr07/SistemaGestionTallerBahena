using Microsoft.AspNetCore.Components;
using ProyectoTallerBahena.App.Contracts.Services;
using ProyectoTallerBahena.Shared.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.App.Components.Pages.Busqueda
{
    public partial class BusquedaProducto
    {
        protected List<Producto> Productos { get; set; }

        [Inject]
        public IProductoService ProductoService { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }
        protected string Busqueda { get; set; } = string.Empty;

        protected List<Producto> ProductosFiltrados => string.IsNullOrWhiteSpace(Busqueda)
            ? Productos
            : Productos
                .Where(e => e.Nombre.Contains(Busqueda, StringComparison.OrdinalIgnoreCase))
                .ToList();
        protected override async Task OnInitializedAsync()
        {
            Productos = (await ProductoService.ObtenerProductosAsync()).ToList();
        }

        protected void IrADetalles(int id)
        {
            Navigation.NavigateTo($"/productos/detalles/{id}");
        }

        protected void IrAEditar(int id)
        {
            Navigation.NavigateTo($"/productos/editar/{id}");
        }
        protected void Volver()
        {
            Navigation.NavigateTo("/control");
        }

    }
}
