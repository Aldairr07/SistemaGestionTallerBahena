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
    public partial class ActualizarMarca
    {
        [Parameter]
        public int Id { get; set; }

        [Inject]
        public IMarcaService MarcaService { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }

        protected Marca Marca { get; set; }
        [Inject]
        public IJSRuntime JS { get; set; }
        private Marca copiaOriginal;
        protected override async Task OnInitializedAsync()
        {
            Marca = await MarcaService.ObtenerMarcaPorIdAsync(Id);
            copiaOriginal = new Marca
            {
                Id = Marca.Id,
                Nombre = Marca.Nombre,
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

                        await MarcaService.ActualizarMarcaAsync(Marca);
                        Navigation.NavigateTo("/marcas");
                        await JS.InvokeVoidAsync("mostrarAlertaSimple", "Actualizado", "El registro fue actualizado correctamente", "success");
                    }
                }
            });
        }

        protected void No()
        {
            Marca.Nombre = copiaOriginal.Nombre;
            Navigation.NavigateTo("/marcas");
        }

    }
}
