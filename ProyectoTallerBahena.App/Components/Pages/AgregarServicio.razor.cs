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
        private List<Carro> CarrosDelCliente => Carros
            .Where(c => c.IdCliente == Servicio.IdCliente)
            .ToList(); protected override void OnInitialized()
        {
            this.Servicio ??= new ();
        }

        private async Task OnSubmit()
        {
            await ErrorService.ManejarError(async () =>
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
            });
        }
        protected override async Task OnInitializedAsync()
        {
            Clientes = (await ClienteService.ObtenerClientesAsync()).ToList();
            Carros = (await CarroService.ObtenerCarrosAsync()).ToList();

            // 1️⃣ SOLO restaurar el servicio si vienes desde seleccionar productos
            if (ServicioState.VieneDeSeleccionProductos && ServicioState.ServicioActual != null)
            {
                this.Servicio = ServicioState.ServicioActual;
                return;
            }

            // 2️⃣ SI NO vienes desde productos → limpiar todo
            ServicioState.ServicioActual = null;
            ServicioState.VieneDeSeleccionProductos = false;

            // 3️⃣ Crear servicio nuevo
            this.Servicio = new Servicio
            {
                FechaAgendada = DateOnly.FromDateTime(DateTime.Today),
                FechaInicio = DateOnly.FromDateTime(DateTime.Today),
                FechaConclusion = DateOnly.FromDateTime(DateTime.Today),
                ProximoServicio = DateOnly.FromDateTime(DateTime.Today),
                FechaEntrega = DateOnly.FromDateTime(DateTime.Today)
            };

            if (IdCliente.HasValue)
            {
                Servicio.IdCliente = IdCliente.Value;
            }
        }
        private void IrASeleccionDeCategorias()
        {
            ServicioState.ServicioActual = this.Servicio;
            ServicioState.VieneDeSeleccionProductos = true;
            NavigationManager.NavigateTo("/servicios/seleccionar-categoria");
        }
        private void Volver()
        {
            Navigation.NavigateTo($"/clientes/detalles/{Servicio.IdCliente}");
        }
    }
}
