using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using ProyectoTallerBahena.App.Contracts.Services;
using ProyectoTallerBahena.Shared.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.App.Components.Pages.Actualizar
{
    public partial class ActualizarPago
    {
        [Parameter]
        public int Id { get; set; }

        [Inject]
        public IPagoService PagoService { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }
        [Inject]
        public IServicioService servicioService { get; set; }
        public List<Servicio> Servicio { get; set; } = [];
        [Inject]
        public IClienteService clienteService { get; set; }
        public List<Cliente> Clientes { get; set; } = [];
        [Inject]
        public IJSRuntime JS { get; set; }
        private Pago copiaOriginal;
        protected Pago Pago { get; set; }
        private IEnumerable<Servicio> ServiciosDelCliente => Servicio
        .Where(s => s.IdCliente == Pago.IdCliente)
        .ToList();
        protected override async Task OnInitializedAsync()
        {
            Pago = await PagoService.ObtenerPagoPorIdAsync(Id);
            this.Servicio = (await servicioService.ObtenerServiciosAsync()).ToList();
            this.Clientes = (await clienteService.ObtenerClientesAsync()).ToList();

            copiaOriginal = new Pago
            {
                Id = Pago.Id,
                Monto = Pago.Monto,
                Anticipo = Pago.Anticipo,
                FechaPago = Pago.FechaPago,
                IdServicio = Pago.IdServicio,
                Servicio = Pago.Servicio,
                IdCliente = Pago.IdCliente,
                Cliente = Pago.Cliente,
            };
        }

        protected async Task GuardarCambios()
        {
            await ErrorService.ManejarError(async () =>
            {
                var resultado = await JS.InvokeAsync<JsonElement>("mostrarConfirmacionActualizacion");
                if (resultado.TryGetProperty("isConfirmed", out JsonElement isConfirmedProp))
                {
                    bool isConfirmed = isConfirmedProp.GetBoolean();

                    if (isConfirmed)
                    {

                        await PagoService.ActualizarPagoAsync(Pago);
                        Navigation.NavigateTo("/pagos");
                        await JS.InvokeVoidAsync("mostrarAlertaSimple", "Actualizado", "El registro fue actualizado correctamente", "success");
                    }
                }
            });

        }

        protected void Cancelar()
        {
            Pago.Monto = copiaOriginal.Monto;
            Pago.Anticipo = copiaOriginal.Anticipo;
            Pago.FechaPago = copiaOriginal.FechaPago;
            Pago.Servicio = copiaOriginal.Servicio;
            Pago.Cliente = copiaOriginal.Cliente;
            Navigation.NavigateTo("/pagos");
        }


    }
}
