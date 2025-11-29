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
        private Servicio copiaOriginal;
        private List<Carro> CarrosDelCliente => Carros
         .Where(c => c.IdCliente == Servicio.IdCliente)
         .ToList();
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

            Clientes = (await ClienteService.ObtenerClientesAsync()).ToList();
            Carros = (await CarroService.ObtenerCarrosAsync()).ToList();
            copiaOriginal = new Servicio
            {
                Id = Servicio.Id,
                Nombre = Servicio.Nombre,
                Descripcion = Servicio.Descripcion,
                Tipo = Servicio.Tipo,
                Estatus = Servicio.Estatus,
                FechaAgendada = Servicio.FechaAgendada,
                FechaInicio = Servicio.FechaInicio,
                FechaConclusion = Servicio.FechaConclusion,
                ProximoServicio = Servicio.ProximoServicio,
                FechaEntrega = Servicio.FechaEntrega,
                PrecioServicio = Servicio.PrecioServicio,
                IdCarro = Servicio.IdCarro,
                Carro = Servicio.Carro,
                IdCliente = Servicio.IdCliente,
                Cliente = Servicio.Cliente,

            };
            // Copia profunda de los productos
            copiaOriginal.ServicioProductos = Servicio.ServicioProductos
                .Select(sp => new ServicioProducto
                {
                    ServicioId = sp.ServicioId,
                    ProductoId = sp.ProductoId,
                    Cantidad = sp.Cantidad,
                    PrecioUnitario = sp.PrecioUnitario,
                    Producto = new Producto
                    {
                        Id = sp.Producto?.Id ?? 0,
                        Nombre = sp.Producto?.Nombre,
                        Precio = sp.Producto?.Precio ?? 0
                    }
                })
                .ToList();
            if (Servicio.ServicioProductos == null)
                Servicio.ServicioProductos = new List<ServicioProducto>();

            foreach (var prod in SeleccionProductoService.ProductosSeleccionados)
            {
                // Verificar si el producto ya existe
                var existente = Servicio.ServicioProductos
                    .FirstOrDefault(p => p.ProductoId == prod.ProductoId);

                if (existente != null)
                {
                    existente.Cantidad += prod.Cantidad; // Sumamos cantidades
                }
                else
                {
                    Servicio.ServicioProductos.Add(new ServicioProducto
                    {
                        ServicioId = Servicio.Id,
                        ProductoId = prod.ProductoId,
                        Cantidad = prod.Cantidad,
                        PrecioUnitario = prod.Precio,

                        // Agregar objeto Producto para que la tabla lo muestre al volver
                        Producto = new Producto
                        {
                            Nombre = prod.Nombre,
                            Precio = prod.Precio
                        }
                    });
                }
            }

            // Limpiar el estado temporal
            SeleccionProductoService.Limpiar();
        }

        protected async Task GuardarCambios()
        {
            await ErrorService.ManejarError(async () =>
            {
                var resultado = await JS.InvokeAsync<JsonElement>("mostrarConfirmacionActualizacion");

                if (resultado.TryGetProperty("isConfirmed", out var isConfirmedProp) &&
                    isConfirmedProp.GetBoolean())
                {
                    await ServicioService.ActualizarServicioAsync(Servicio);
                    Navigation.NavigateTo("/servicios");
                    await JS.InvokeVoidAsync("mostrarAlertaSimple", "Actualizado", "El registro fue actualizado correctamente", "success");
                }
            });
        }
        protected void Cancelar()
        {

            Servicio.Nombre = copiaOriginal.Nombre;
            Servicio.Descripcion = copiaOriginal.Descripcion;
            Servicio.Tipo = copiaOriginal.Tipo;
            Servicio.Estatus = copiaOriginal.Estatus;
            Servicio.FechaAgendada = copiaOriginal.FechaAgendada;
            Servicio.FechaInicio = copiaOriginal.FechaInicio;
            Servicio.FechaConclusion = copiaOriginal.FechaConclusion;
            Servicio.ProximoServicio = copiaOriginal.ProximoServicio;
            Servicio.FechaEntrega = copiaOriginal.FechaEntrega;
            Servicio.PrecioServicio = copiaOriginal.PrecioServicio;
            Servicio.Carro = copiaOriginal.Carro;
            Servicio.Cliente = copiaOriginal.Cliente;

            Servicio.ServicioProductos = copiaOriginal.ServicioProductos
            .Select(sp => new ServicioProducto
            {
                ServicioId = sp.ServicioId,
                ProductoId = sp.ProductoId,
                Cantidad = sp.Cantidad,
                PrecioUnitario = sp.PrecioUnitario,
                Producto = sp.Producto
            })
            .ToList();

            Navigation.NavigateTo("/servicios");
        }

        private void IrASeleccionDeCategorias()
        {
            ServicioState.ServicioActual = Servicio;
            Navigation.NavigateTo("/servicios/seleccionar-categoria-actualizar"); 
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
