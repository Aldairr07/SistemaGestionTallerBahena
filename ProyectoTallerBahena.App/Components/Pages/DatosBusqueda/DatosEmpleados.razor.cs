using Microsoft.AspNetCore.Components;
using ProyectoTallerBahena.App.Contracts.Services;
using ProyectoTallerBahena.Shared.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.App.Components.Pages.DatosBusqueda
{
    public partial class DatosEmpleados
    {
        [Parameter]
        public int Id { get; set; }

        [Inject]
        public IEmpleadoService EmpleadoService { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }

        protected Empleado Empleado { get; set; }
        protected override async Task OnInitializedAsync()
        {
            Empleado = await EmpleadoService.ObtenerEmpleadoPorIdAsync(Id);
        }

        protected void Volver()
        {
            Navigation.NavigateTo("/empleados");
        }
        protected async Task Eliminar()
        {
            await EmpleadoService.EliminarEmpleadoAsync(Id);
            Navigation.NavigateTo("/empleados");
        }


    }
}
