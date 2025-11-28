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
    public partial class AgregarEmpleado
    {
        [SupplyParameterFromForm]
        public Empleado Empleado { get; set; }
        [Inject]
        public IEmpleadoService EmpleadoService { get; set; }
        [Inject]
        public IJSRuntime JS {  get; set; }
        protected bool IsSaved = false;
        [Inject]
        public NavigationManager Navigation { get; set; }

        protected override void OnInitialized()
        {
            this.Empleado ??= new();
            Empleado.FechaNacimiento = DateOnly.FromDateTime(DateTime.Today);
        }

        private async Task OnSubmit()
        {
            await ErrorService.ManejarError(async () =>
            {

                await EmpleadoService.CrearEmpleadoAsync(this.Empleado);
                this.IsSaved = true;
                await JS.InvokeVoidAsync("mostrarAlertaSimple", "Agregado", "Registro Agregado Con Éxito", "success");
                Navigation.NavigateTo("/");
            });
        }

    }
}
