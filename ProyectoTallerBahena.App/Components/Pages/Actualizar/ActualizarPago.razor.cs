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

        protected Pago Pago { get; set; }

        protected override async Task OnInitializedAsync()
        {
            Pago = await PagoService.ObtenerPagoPorIdAsync(Id);
            this.Servicio = (await servicioService.ObtenerServiciosAsync()).ToList();
            this.Clientes = (await clienteService.ObtenerClientesAsync()).ToList();


        }

        protected async Task GuardarCambios()
        {
            await PagoService.ActualizarPagoAsync(Pago);
            Navigation.NavigateTo("/pagos");
        }

        protected void Cancelar()
        {
            Navigation.NavigateTo("/pagos");
        }


    }
}
