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
    public partial class BusquedaPago
    {
        protected List<Pago> Pagos { get; set; }

        [Inject]
        public IPagoService PagoService { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }
        protected string Busqueda { get; set; } = string.Empty;

        protected override async Task OnInitializedAsync()
        {
            Pagos = (await PagoService.ObtenerPagosAsync()).ToList();
        }

        protected void IrADetalles(int id)
        {
            Navigation.NavigateTo($"/pagos/detalles/{id}");
        }

        protected void IrAEditar(int id)
        {
            Navigation.NavigateTo($"/pagos/editar/{id}");
        }
        protected void Volver()
        {
            Navigation.NavigateTo("/control");
        }

    }
}
