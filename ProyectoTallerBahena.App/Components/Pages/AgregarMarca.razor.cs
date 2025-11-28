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
    public partial class AgregarMarca
    {
        [SupplyParameterFromForm]
        public Marca Marca { get; set; }
        [Inject]
        public IMarcaService MarcaService { get; set; }
        [Inject]
        public IJSRuntime JS {  get; set; }
        protected bool IsSaved = false;
        [Inject]
        public NavigationManager Navigation { get; set; }

        protected override void OnInitialized()
        {
            this.Marca ??= new();
        }

        private async Task OnSubmit()
        {
            await ErrorService.ManejarError(async () =>
            {

                await MarcaService.CrearMarcaAsync(this.Marca);
                this.IsSaved = true;
                await JS.InvokeVoidAsync("mostrarAlertaSimple", "Agregado", "Registro Agregado Con Éxito", "success");
                Navigation.NavigateTo("/");
            });
        }
    }
}
