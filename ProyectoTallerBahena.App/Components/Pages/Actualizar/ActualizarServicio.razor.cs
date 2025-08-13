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
        protected override async Task OnInitializedAsync()
        {
            Servicio = await ServicioService.ObtenerServicioPorIdAsync(Id);
            this.Clientes = (await ClienteService.ObtenerClientesAsync()).ToList();
            this.Carros = (await CarroService.ObtenerCarrosAsync()).ToList();
        }

        protected async Task GuardarCambios()
{
    // Primero, asignamos los productos seleccionados al objeto de servicio en memoria.
    // Esto asegura que si el usuario confirma, el objeto 'Servicio' está completo y listo para ser guardado.
    Servicio.ServicioProductos = SeleccionProductoService.ProductosSeleccionados
        .Select(p => new ServicioProducto
        {
            ServicioId = this.Id, // Aseguramos que la FK esté presente
            ProductoId = p.ProductoId,
            Cantidad = p.Cantidad
        }).ToList();

    var resultado = await JS.InvokeAsync<JsonElement>("mostrarConfirmacionActualizacion");
    if (resultado.TryGetProperty("isConfirmed", out JsonElement isConfirmedProp))
    {
        bool isConfirmed = isConfirmedProp.GetBoolean();

        if (isConfirmed)
        {
            // Solo si se confirma, se manda a actualizar el servicio completo a la base de datos.
            await ServicioService.ActualizarServicioAsync(Servicio);
            Navigation.NavigateTo("/servicios");
            await JS.InvokeVoidAsync("mostrarAlertaSimple", "Actualizado", "El registro fue actualizado correctamente", "success");
        }
        // Si no se confirma (isConfirmed es false), no se hace nada, y los cambios a Servicio.ServicioProductos
        // no se persisten porque nunca se llamó a ActualizarServicioAsync.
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
    }
}
