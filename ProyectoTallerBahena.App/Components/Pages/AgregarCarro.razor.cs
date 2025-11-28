using CurrieTechnologies.Razor.SweetAlert2;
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
    public partial class AgregarCarro
    {
        [Parameter]
        public int? IdCliente { get; set; }
        [SupplyParameterFromForm]
        public Carro Carro { get; set; }
        [Inject]
        public ICarroService CarroService { get; set; }
        [Inject]    
        public IClienteService ClienteService { get; set; }
        public List<Cliente> Cliente { get; set; } = [];
        protected bool IsSaved = false;
        [Inject]
        public IJSRuntime JS {  get; set; }
        [Inject]
        public NavigationManager Navigation { get; set; }
        protected override void OnInitialized()
        {
            this.Carro ??= new();
        }

        private async Task OnSubmit()
        {
            await ErrorService.ManejarError(async () =>
            {

                await CarroService.CrearCarroAsync(this.Carro);
                this.IsSaved = true;
                await JS.InvokeVoidAsync("mostrarAlertaSimple", "Agregado", "Registro Agregado Con Éxito", "success");
                Navigation.NavigateTo("/");
            });
        }
        protected override async Task OnInitializedAsync()
        {
            this.Cliente = (await ClienteService.ObtenerClientesAsync()).ToList();
            if (IdCliente.HasValue)
            {
                Carro.IdCliente = IdCliente.Value;
            }
        }
        private void Volver()
        {
            Navigation.NavigateTo($"/clientes/detalles/{Carro.IdCliente}");
        }

    }
}
