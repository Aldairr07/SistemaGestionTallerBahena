using Microsoft.AspNetCore.Components;
using ProyectoTallerBahena.App.Contracts.Services;
using ProyectoTallerBahena.Shared.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.App.Components.Pages.Busqueda
{
    public partial class BusquedaEmpleado
    {
        protected List<Empleado> Empleados { get; set; }

        [Inject]
        public IEmpleadoService EmpleadoService { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }
        protected string Busqueda { get; set; } = string.Empty;

        protected List<Empleado> EmpleadosFiltrados => string.IsNullOrWhiteSpace(Busqueda)
            ? Empleados
            : Empleados
                .Where(e => e.Nombre.Contains(Busqueda, StringComparison.OrdinalIgnoreCase))
                .ToList();
        protected override async Task OnInitializedAsync()
        {
            Empleados = (await EmpleadoService.ObtenerEmpleadosAsync()).ToList();
        }

        protected void IrADetalles(int id)
        {
            Navigation.NavigateTo($"/empleados/detalles/{id}");
        }

        protected void IrAEditar(int id)
        {
            Navigation.NavigateTo($"/empleados/editar/{id}");
        }
        protected void Volver()
        {
            Navigation.NavigateTo("/control");
        }

    }
}
