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
    public partial class ActualizarProducto
    {
        [Parameter]
        public int Id { get; set; }

        [Inject]
        public IProductoService ProductoService { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }

        protected Producto Producto { get; set; }
        [Inject]
        public IMarcaService MarcaService { get; set; }
        public List<Marca> Marcas { get; set; } = [];
        [Inject]
        public IRefaccionariaService refaccionariaService { get; set; }
        public List<Refaccionaria> Refaccionarias { get; set; } = [];
        [Inject]
        public IJSRuntime JS { get; set; }
        private Producto copiaOriginal;
        protected override async Task OnInitializedAsync()
        {
            Producto = await ProductoService.ObtenerProductoPorIdAsync(Id);
            this.Marcas = (await MarcaService.ObtenerMarcasAsync()).ToList();
            this.Refaccionarias = (await refaccionariaService.ObtenerRefaccionariasAsync()).ToList();
            copiaOriginal = new Producto
            {
                Id = Producto.Id,
                Nombre = Producto.Nombre,
                Categoria = Producto.Categoria,
                Precio = Producto.Precio,
                IdMarca = Producto.IdMarca,
                Marca = Producto.Marca,
                IdRefaccionaria = Producto.IdRefaccionaria,
                Refaccionaria = Producto.Refaccionaria,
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

                        await ProductoService.ActualizarProductoAsync(Producto);
                        Navigation.NavigateTo("/productos");
                        await JS.InvokeVoidAsync("mostrarAlertaSimple", "Actualizado", "El registro fue actualizado correctamente", "success");
                    }
                }
            });
        }

        protected void Cancelar()
        {
            Producto.Nombre = copiaOriginal.Nombre;
            Producto.Categoria = copiaOriginal.Categoria;
            Producto.Precio = copiaOriginal.Precio;
            Producto.Marca = copiaOriginal.Marca;
            Producto.Refaccionaria = copiaOriginal.Refaccionaria;
            Navigation.NavigateTo("/productos");
        }

    }
}
