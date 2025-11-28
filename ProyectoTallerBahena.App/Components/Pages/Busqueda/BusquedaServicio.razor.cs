using Microsoft.AspNetCore.Components;
using ProyectoTallerBahena.App.Contracts.Services;
using ProyectoTallerBahena.Shared.Domain;
using ProyectoTallerBahena.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.App.Components.Pages.Busqueda
{
    public partial class BusquedaServicio
    {
        protected List<Servicio> Servicios { get; set; }

        [Inject]
        public IServicioService ServicioService { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }
        protected string Busqueda { get; set; } = string.Empty;

        protected List<Servicio> ServiciosFiltrados => string.IsNullOrWhiteSpace(Busqueda)
            ? Servicios
            : Servicios
                .Where(e => e.Nombre.Contains(Busqueda, StringComparison.OrdinalIgnoreCase))
                .ToList();
        protected override async Task OnInitializedAsync()
        {
            Servicios = (await ServicioService.ObtenerServiciosAsync()).ToList();
            Servicios = Servicios
           .OrderBy(s => s.Estatus == EstatusEnum.Servicio ? 0 :
                         s.Estatus == EstatusEnum.Espera ? 1 : 2)
           .ToList();
        }

        protected void IrADetalles(int id)
        {
            Navigation.NavigateTo($"/servicios/detalles/{id}");
        }

        protected void IrAEditar(int id)
        {
            Navigation.NavigateTo($"/servicios/editar/{id}");
        }
        protected void Volver()
        {
            Navigation.NavigateTo("/control");
        }

        public string ClaseEstado(Servicio s)
        {
            return s.Estatus switch
            {
                EstatusEnum.Servicio => "estado-badge estado-proceso",
                EstatusEnum.Espera => "estado-badge estado-espera",
                EstatusEnum.Terminado => "estado-badge estado-terminado",
                _ => "estado-badge"
            };
        }
    }
}
