using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using ProyectoTallerBahena.App.Contracts.Services;
using ProyectoTallerBahena.Shared.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.App.Components.Pages
{
    public partial class AgregarRefaccionaria
    {
        [SupplyParameterFromForm]
        public Refaccionaria Refaccionaria { get; set; }
        [Inject]
        public IRefaccionariaService RefaccionariaService { get; set; }
        [Inject]
        public IJSRuntime JS {  get; set; }
        protected bool IsSaved = false;
        [Inject]
        public NavigationManager Navigation { get; set; }

        protected override void OnInitialized()
        {
            this.Refaccionaria ??= new();
        }

        private async Task OnSubmit()
        {
            await ErrorService.ManejarError(async () =>
            {

                // Traer lista de clientes existentes
                var refaccionariasExistentes = await RefaccionariaService.ObtenerRefaccionariasAsync();

                // Validar teléfono duplicado
                if (!string.IsNullOrWhiteSpace(Refaccionaria.Telefono) &&
                    refaccionariasExistentes.Any(c => c.Telefono != null &&
                                                c.Telefono.Equals(Refaccionaria.Telefono, StringComparison.OrdinalIgnoreCase)))
                {
                    await JS.InvokeVoidAsync("mostrarAlertaSimple", "Error", "El teléfono ya está registrado con otra refaccionaria", "error");
                    return;
                }


                await RefaccionariaService.CrearRefaccionariaAsync(this.Refaccionaria);
                this.IsSaved = true;
                await JS.InvokeVoidAsync("mostrarAlertaSimple", "Agregado", "Registro Agregado Con Éxito", "success");
                Navigation.NavigateTo("/");
            });
        }
    }
}
