using Microsoft.AspNetCore.Components;
using ProyectoTallerBahena.App.Contracts.Services;
using ProyectoTallerBahena.Shared.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.App.Components.Pages.Actualizar
{
    public partial class ActualizarProducto
    {
        [Parameter]
        public int Id { get; set; }

        [Inject]
        public IProductoService ProductoService { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }

        protected Producto Producto { get; set; }
        [Inject]
        public IMarcaService MarcaService { get; set; }
        public List<Marca> Marcas { get; set; } = [];
        [Inject]
        public IRefaccionariaService refaccionariaService { get; set; }
        public List<Refaccionaria> Refaccionarias { get; set; } = [];

        protected override async Task OnInitializedAsync()
        {
            Producto = await ProductoService.ObtenerProductoPorIdAsync(Id);
            this.Marcas = (await MarcaService.ObtenerMarcasAsync()).ToList();
            this.Refaccionarias = (await refaccionariaService.ObtenerRefaccionariasAsync()).ToList();

        }

        protected async Task GuardarCambios()
        {
            await ProductoService.ActualizarProductoAsync(Producto);
            Navigation.NavigateTo("/productos");
        }

        protected void Cancelar()
        {
            Navigation.NavigateTo("/productos");
        }

    }
}
