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
    public partial class AgregarPago
    {
        [SupplyParameterFromForm]
        public Pago Pago { get; set; }
        [Inject]
        public IPagoService PagoService { get; set; }
        protected string Message = string.Empty;
        protected bool IsSaved = false;
        [Inject]
        public IServicioService servicioService { get; set; }
        public List<Servicio> Servicio { get; set; } = [];
        [Inject]
        public IClienteService clienteService { get; set; }
        public List<Cliente> Clientes { get; set; } = [];


        protected override void OnInitialized()
        {
            this.Pago ??= new();
        }
        private async Task OnSubmit()
        {
            await PagoService.CrearPagoAsync(this.Pago);
            this.Message = "GUARDADO";
            this.IsSaved = true;
        }

        protected override async Task OnInitializedAsync()
        {
            this.Servicio = (await servicioService.ObtenerServiciosAsync()).ToList();
            this.Clientes = (await clienteService.ObtenerClientesAsync()).ToList();

        }

    }
}
