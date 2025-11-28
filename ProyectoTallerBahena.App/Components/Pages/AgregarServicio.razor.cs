using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using ProyectoTallerBahena.App.Contracts.Services;
using ProyectoTallerBahena.App.Dto;
using ProyectoTallerBahena.Shared.Domain;
using ProyectoTallerBahena.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.App.Components.Pages
{
    public partial class AgregarServicio
    {
        [Parameter]
        public int? IdCliente { get; set; }
        [SupplyParameterFromForm]
        public Servicio Servicio { get; set; }
        [Inject]
        public IServicioService ServicioService { get; set; }
        [Inject]
        public IClienteService ClienteService { get; set; }
        public List<Cliente> Clientes { get; set; } = [];
        [Inject]
        public ICarroService CarroService { get; set; }
        public List<Carro> Carros { get; set; } = [];
        [Inject]
        public NavigationManager NavigationManager { get; set; }
        [Inject]
        public IJSRuntime JS {  get; set; }
        [Inject]
        public SeleccionProductoService SeleccionProductoService { get; set; }
        protected bool IsSaved = false;
        [Inject]
        public NavigationManager Navigation { get; set; }
        [Inject]
        public ServicioState ServicioState { get; set; }
        protected override void OnInitialized()
        {
            this.Servicio ??= new ();
        }

        private async Task OnSubmit()
        {
                    Servicio.ServicioProductos = SeleccionProductoService.ProductosSeleccionados
                   .Select(p => new ServicioProducto
                   {
                       ProductoId = p.ProductoId,
                       Cantidad = p.Cantidad
                   }).ToList();

            await ServicioService.CrearServicioAsync(this.Servicio);
            SeleccionProductoService.Limpiar();
            this.IsSaved = true;
            await JS.InvokeVoidAsync("mostrarAlertaSimple", "Agregado", "Registro Agregado Con Éxito", "success");
            Navigation.NavigateTo("/");
        }
        protected override async Task OnInitializedAsync()
        {
            this.Clientes = (await ClienteService.ObtenerClientesAsync()).ToList();
            this.Carros = (await CarroService.ObtenerCarrosAsync()).ToList();
            if (ServicioState.ServicioActual != null)
            {
                // Si ya hay algo guardado, úsalo
                this.Servicio = ServicioState.ServicioActual;
            }
            else
            {
                // Si es la primera vez que entras
                this.Servicio ??= new Servicio();

                Servicio.FechaAgendada = DateOnly.FromDateTime(DateTime.Today);
                Servicio.FechaInicio = DateOnly.FromDateTime(DateTime.Today);
                Servicio.FechaConclusion = DateOnly.FromDateTime(DateTime.Today);
                Servicio.ProximoServicio = DateOnly.FromDateTime(DateTime.Today);
                Servicio.FechaEntrega = DateOnly.FromDateTime(DateTime.Today);

                if (IdCliente.HasValue)
                {
                    Servicio.IdCliente = IdCliente.Value;
                }

                // Guarda el servicio para siguientes navegaciones
                ServicioState.ServicioActual = this.Servicio;
            }
        }
        private void IrASeleccionDeCategorias()
        {
            ServicioState.ServicioActual = this.Servicio; 
            NavigationManager.NavigateTo("/servicios/seleccionar-categoria");
        }
        private void Volver()
        {
            Navigation.NavigateTo($"/clientes/detalles/{Servicio.IdCliente}");
        }
    }
}
