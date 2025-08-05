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
    public partial class ActualizarRefaccionaria
    {
        [Parameter]
        public int Id { get; set; }

        [Inject]
        public IRefaccionariaService RefaccionariaService { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }

        protected Refaccionaria Refaccionaria { get; set; }
        [Inject]
        public IJSRuntime JS { get; set; }

        protected override async Task OnInitializedAsync()
        {
            Refaccionaria = await RefaccionariaService.ObtenerRefaccionariaPorIdAsync(Id);
        }

        protected async Task GuardarCambios()
        {
            var resultado = await JS.InvokeAsync<JsonElement>("mostrarConfirmacionActualizacion");
            if (resultado.TryGetProperty("isConfirmed", out JsonElement isConfirmedProp))
            {
                bool isConfirmed = isConfirmedProp.GetBoolean();

                if (isConfirmed)
                {

                    await RefaccionariaService.ActualizarRefaccionariaAsync(Refaccionaria);
                    Navigation.NavigateTo("/refaccionarias");
                    await JS.InvokeVoidAsync("mostrarAlertaSimple", "Actualizado", "El registro fue actualizado correctamente", "success");
                }
            }

        }

        protected void Cancelar()
        {
            Navigation.NavigateTo("/refaccionarias");
        }
    }
}
