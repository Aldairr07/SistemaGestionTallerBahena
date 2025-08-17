using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using ProyectoTallerBahena.App.Contracts.Services;
using ProyectoTallerBahena.App.Dto;
using ProyectoTallerBahena.Shared.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.App.Components.Pages.Actualizar
{
    public partial class ActualizarServicio
    {
        [Parameter]
        public int Id { get; set; }

        [Inject]
        public IServicioService ServicioService { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }

        protected Servicio Servicio { get; set; }
        [Inject]
        public IClienteService ClienteService { get; set; }
        public List<Cliente> Clientes { get; set; } = [];
        [Inject]
        public ICarroService CarroService { get; set; }
        public List<Carro> Carros { get; set; } = [];
        [Inject]
        public IJSRuntime JS { get; set; }
        [Inject]
        public SeleccionProductoService SeleccionProductoService { get; set; }
        [Inject]
        public ServicioState ServicioState { get; set; }
        private ServicioProducto ProductoParaEditar;
        private int CantidadEditar;
        protected override async Task OnInitializedAsync()
        {
            if (ServicioState.ServicioActual != null && ServicioState.ServicioActual.Id == Id)
            {
                Servicio = ServicioState.ServicioActual;
            }
            else
            {
                Servicio = await ServicioService.ObtenerServicioPorIdAsync(Id);

                ServicioState.ServicioActual = Servicio;
            }

            this.Clientes = (await ClienteService.ObtenerClientesAsync()).ToList();
            this.Carros = (await CarroService.ObtenerCarrosAsync()).ToList();
        }

        protected async Task GuardarCambios()
        {
            var resultado = await JS.InvokeAsync<JsonElement>("mostrarConfirmacionActualizacion");

            if (resultado.TryGetProperty("isConfirmed", out var isConfirmedProp) &&
                isConfirmedProp.GetBoolean())
            {
                await ServicioService.ActualizarServicioAsync(Servicio);
                Navigation.NavigateTo("/servicios");
                await JS.InvokeVoidAsync("mostrarAlertaSimple", "Actualizado", "El registro fue actualizado correctamente", "success");
            }
        }
        protected void Cancelar()
        {
            Navigation.NavigateTo("/servicios");
        }

        private void IrASeleccionDeCategorias()
        {
            ServicioState.ServicioActual = Servicio;
            Navigation.NavigateTo("/servicios/seleccionar-categoria"); 
        }
        private void EliminarProducto(int productoId)
        {
            var item = Servicio.ServicioProductos.FirstOrDefault(p => p.ProductoId == productoId);
            if (item != null)
                Servicio.ServicioProductos.Remove(item);
        }
        private void EditarCantidad(ServicioProducto sp)
        {
            ProductoParaEditar = sp;
            CantidadEditar = sp.Cantidad;
        }

        private void ConfirmarActualizarCantidad(ServicioProducto sp)
        {
            sp.Cantidad = CantidadEditar;
            ProductoParaEditar = null;
        }

        private void CancelarEditarCantidad()
        {
            ProductoParaEditar = null;
        }
    }
}
