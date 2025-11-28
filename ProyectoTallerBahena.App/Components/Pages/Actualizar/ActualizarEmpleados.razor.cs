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
    public partial class ActualizarEmpleados
    {
        [Parameter]
        public int Id { get; set; }

        [Inject]
        public IEmpleadoService EmpleadoService { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }

        protected Empleado Empleado { get; set; }
        [Inject]
        public IJSRuntime JS { get; set; }
        private Empleado copiaOriginal;
        protected override async Task OnInitializedAsync()
        {
            Empleado = await EmpleadoService.ObtenerEmpleadoPorIdAsync(Id);

            copiaOriginal = new Empleado
            {
                Id = Empleado.Id,
                Nombre = Empleado.Nombre,
                FechaNacimiento = Empleado.FechaNacimiento,
                Sexo = Empleado.Sexo,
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

                        await EmpleadoService.ActualizarEmpleadoAsync(Empleado);
                        Navigation.NavigateTo("/empleados");
                        await JS.InvokeVoidAsync("mostrarAlertaSimple", "Actualizado", "El registro fue actualizado correctamente", "success");
                    }
                }
            });

        }

        protected void Cancelar()
        {
            Empleado.Nombre = copiaOriginal.Nombre;
            Empleado.FechaNacimiento = copiaOriginal.FechaNacimiento;
            Empleado.Sexo = copiaOriginal.Sexo;
            Navigation.NavigateTo("/empleados");
        }

    }
}
