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
        public decimal AdeudoActual { get; set; } = 0;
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
        private void OnServicioChanged(ChangeEventArgs e)
        {
            int id = int.Parse(e.Value.ToString());
            Pago.IdServicio = id;

            var servicio = Servicio.FirstOrDefault(s => s.Id == id);

            if (servicio != null)
            {
                AdeudoActual = servicio.Adeudo ?? 0; // 
            }

            // Limpiar anticipo
            Pago.Anticipo = 0;
        }

        private async Task ValidarAnticipo(ChangeEventArgs e)
        {
            if (!decimal.TryParse(e.Value?.ToString(), out decimal anticipo))
                return;

            Pago.Anticipo = anticipo;

            if (anticipo > AdeudoActual)
            {
                Pago.Anticipo = 0;

                // OPCIÓN A — Función personalizada
                await JS.InvokeVoidAsync("mostrarErrorAnticipo",
                    "El anticipo no puede ser mayor al adeudo. Este servicio ya está pagado.");
            }
        }
    }
}
