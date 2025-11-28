using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using ProyectoTallerBahena.App.Contracts.Services;
using ProyectoTallerBahena.App.Services;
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
        private Refaccionaria copiaOriginal;

        protected override async Task OnInitializedAsync()
        {
            Refaccionaria = await RefaccionariaService.ObtenerRefaccionariaPorIdAsync(Id);
            // clonar la entidad para que no se actualice el original en memoria
            copiaOriginal = new Refaccionaria
            {
                Id = Refaccionaria.Id,
                Nombre = Refaccionaria.Nombre,
                Direccion = Refaccionaria.Direccion,
                Telefono = Refaccionaria.Telefono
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
                        // Traer lista de clientes existentes
                        var refaccionariasExistentes = await RefaccionariaService.ObtenerRefaccionariasAsync();

                        if (refaccionariasExistentes.Any(c => c.Id != Refaccionaria.Id && c.Telefono == Refaccionaria.Telefono))
                        {
                            await JS.InvokeVoidAsync("mostrarAlertaSimple", "Error", "El teléfono ya está registrado con otra refaccionaria.", "error");
                            return;
                        }
                        await RefaccionariaService.ActualizarRefaccionariaAsync(Refaccionaria);
                        Navigation.NavigateTo("/refaccionarias");
                        await JS.InvokeVoidAsync("mostrarAlertaSimple", "Actualizado", "El registro fue actualizado correctamente", "success");
                    }
                }
            });
        }

        protected void Cancelar()
        {
            Refaccionaria.Nombre = copiaOriginal.Nombre;
            Refaccionaria.Direccion = copiaOriginal.Direccion;
            Refaccionaria.Telefono = copiaOriginal.Telefono;


            Navigation.NavigateTo("/refaccionarias");
        }
    }
}
