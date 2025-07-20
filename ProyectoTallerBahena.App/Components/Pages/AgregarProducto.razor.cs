using Microsoft.AspNetCore.Components;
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
        protected string Message = string.Empty;
        protected bool IsSaved = false;

        protected override void OnInitialized()
        {
            this.Producto ??= new ();
        }

        private async Task OnSubmit()
        {
            await ProductoService.CrearProductoAsync(this.Producto);
            this.Message = "REGISTRO AGREGADO";
            this.IsSaved = true;
        }
        protected async override Task OnInitializedAsync()
        {
            this.Marcas = (await MarcaService.ObtenerMarcasAsync()).ToList();
            this.Refaccionarias = (await refaccionariaService.ObtenerRefaccionariasAsync()).ToList();
        }

    }
}
