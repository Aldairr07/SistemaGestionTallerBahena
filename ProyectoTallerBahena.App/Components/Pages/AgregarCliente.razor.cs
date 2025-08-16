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
    public partial class AgregarCliente
    {
        [SupplyParameterFromForm]
        public Cliente Cliente { get; set; }
        [Inject]
        public IClienteService ClientesService { get; set; }
        [Inject]
        public IJSRuntime JS { get; set; }
        protected bool IsSaved = false;
        [Inject]
        public NavigationManager Navigation { get; set; }

        protected override void OnInitialized()
        {
            this.Cliente ??= new();
        }

        private async Task OnSubmit()
        {
            await ClientesService.CrearClienteAsync(this.Cliente);
            this.IsSaved = true;
            await JS.InvokeVoidAsync("mostrarAlertaSimple", "Agregado", "Registro Agregado Con Éxito", "success");

        }
        protected void Guardar()
        {
            Navigation.NavigateTo("/");
        }

    }

}

