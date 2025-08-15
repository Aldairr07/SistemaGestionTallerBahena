using Microsoft.AspNetCore.Components;
using ProyectoTallerBahena.App.Contracts.Services;
using ProyectoTallerBahena.App.Dto;
using ProyectoTallerBahena.App.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.App.Components.Pages.SeleccionProducto
{
    public partial class SeleccionarProducto
    {
        [Parameter]
        [SupplyParameterFromQuery]
        public int Categoria { get; set; }
        [Inject]
        public IProductoService ProductoService { get; set; }
        [Inject]
        public SeleccionProductoService SeleccionProductoService { get; set; }
        [Inject]
        public NavigationManager NavigationManager { get; set; }

        private List<ProductoConCantidad> productos;
        private List<ProductoConCantidad> seleccionados => productos;


        protected override async Task OnInitializedAsync()
        {
            var productosFiltrados = await ProductoService.ObtenerProductosAsync();
            productos = productosFiltrados
                .Where(p => (int)p.Categoria == Categoria)
                .Select(p => new ProductoConCantidad
                {
                    ProductoId = p.Id,
                    Nombre = p.Nombre,
                    Precio = p.Precio,
                    Cantidad = 0
                })
                .ToList();
        }

        private void ConfirmarSeleccion()
        {
            foreach (var producto in productos.Where(p => p.Cantidad > 0))
            {
                SeleccionProductoService.AgregarProducto(producto);
            }

            NavigationManager.NavigateTo("/servicios/seleccionar-categoria");
        }
        protected void Volver()
        {
            NavigationManager.NavigateTo("/servicios/seleccionar-categoria");
        }

    }
}
