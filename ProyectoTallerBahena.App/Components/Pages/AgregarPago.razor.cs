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
    public partial class AgregarPago
    {
        [Parameter]
        public int? IdCliente { get; set; }
        [SupplyParameterFromForm]
        public Pago Pago { get; set; }
        [Inject]
        public IPagoService PagoService { get; set; }
        [Inject]
        public IServicioService servicioService { get; set; }
        public List<Servicio> Servicio { get; set; } = [];
        [Inject]
        public IClienteService clienteService { get; set; }
        public List<Cliente> Clientes { get; set; } = [];
        [Inject]
        public IJSRuntime JS {  get; set; }
        protected bool IsSaved = false;
        [Inject]
        public NavigationManager Navigation { get; set; }

        protected override void OnInitialized()
        {
            this.Pago ??= new();
            Pago.FechaPago = DateOnly.FromDateTime(DateTime.Today);
        }
        private async Task OnSubmit()
        {
            await ErrorService.ManejarError(async () =>
            {

                await PagoService.CrearPagoAsync(this.Pago);
                this.IsSaved = true;
                await JS.InvokeVoidAsync("mostrarAlertaSimple", "Agregado", "Registro Agregado Con Éxito", "success");
                Navigation.NavigateTo("/");
            });
        }

        protected override async Task OnInitializedAsync()
        {
            this.Servicio = (await servicioService.ObtenerServiciosAsync()).ToList();
            this.Clientes = (await clienteService.ObtenerClientesAsync()).ToList();
            if (IdCliente.HasValue)
            {
                Pago.IdCliente = IdCliente.Value;
            }

        }
        private void Volver()
        {
            Navigation.NavigateTo($"/clientes/detalles/{Pago.IdCliente}");
        }

    }
}
