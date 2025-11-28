using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using ProyectoTallerBahena.App.Contracts.Services;
using ProyectoTallerBahena.Shared.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.App.Components.Pages
{
    public partial class AgregarProducto
    {
        [SupplyParameterFromForm]
        public Producto Producto { get; set; }
        [Inject]
        public IProductoService ProductoService { get; set; }
        [Inject]
        public IMarcaService MarcaService { get; set; }
        public List<Marca> Marcas { get; set; } = [];
        [Inject]
        public IRefaccionariaService refaccionariaService { get; set; }
        public List<Refaccionaria> Refaccionarias { get; set; } = [];
        [Inject]
        public IJSRuntime JS { get; set; }
        protected bool IsSaved = false;
        [Inject]
        public NavigationManager Navigation { get; set; }

        protected override void OnInitialized()
        {
            this.Producto ??= new ();
        }

        private async Task OnSubmit()
        {
            await ErrorService.ManejarError(async () =>
            {

                await ProductoService.CrearProductoAsync(this.Producto);
                this.IsSaved = true;
                await JS.InvokeVoidAsync("mostrarAlertaSimple", "Agregado", "Registro Agregado Con Éxito", "success");
                Navigation.NavigateTo("/");
            });
        }
        protected async override Task OnInitializedAsync()
        {
            this.Marcas = (await MarcaService.ObtenerMarcasAsync()).ToList();
            this.Refaccionarias = (await refaccionariaService.ObtenerRefaccionariasAsync()).ToList();
        }

    }
}
