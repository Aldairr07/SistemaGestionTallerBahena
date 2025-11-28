using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using ProyectoTallerBahena.App.Contracts.Repositories;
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
    public partial class ActualizarCarros
    {
        [Parameter]
        public int Id { get; set; }

        [Inject]
        public ICarroService CarroService { get; set; }
        [Inject]
        public IClienteService ClienteService { get; set; }   
        [Inject]
        public NavigationManager Navigation { get; set; }
        [Inject]
        public IJSRuntime JS { get; set; }

        protected Carro Carro { get; set; }
        public List<Cliente> Cliente { get; set; } = [];
        private Carro copiaOriginal;
        protected override async Task OnInitializedAsync()
        {
            Carro = await CarroService.ObtenerCarroPorIdAsync(Id);
            Cliente =( await ClienteService.ObtenerClientesAsync()).ToList();
            copiaOriginal = new Carro
            {
                Id = Carro.Id,
                Modelo = Carro.Modelo,
                Año = Carro.Año,
                Marca = Carro.Marca,
                IdCliente = Carro.IdCliente,
                Cliente = Carro.Cliente,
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

                        await CarroService.ActualizarCarroAsync(Carro);
                        Navigation.NavigateTo("/carros");

                        await JS.InvokeVoidAsync("mostrarAlertaSimple", "Actualizado", "El registro fue actualizado correctamente", "success");
                    }
                }
            });
        }

        protected void Cancelar()
        {
            Carro.Modelo = copiaOriginal.Modelo;
            Carro.Marca = copiaOriginal.Marca;
            Carro.Año = copiaOriginal.Año;
            Carro.Cliente  = copiaOriginal.Cliente;
            Navigation.NavigateTo("/carros");
        }


    }
}
