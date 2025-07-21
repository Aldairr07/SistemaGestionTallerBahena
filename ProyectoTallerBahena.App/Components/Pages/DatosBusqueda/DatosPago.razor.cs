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
    public partial class DatosPago
    {
        [Parameter]
        public int Id { get; set; }

        [Inject]
        public IPagoService PagoService { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }

        protected Pago Pago { get; set; }
        protected override async Task OnInitializedAsync()
        {
            Pago = await PagoService.ObtenerPagoPorIdAsync(Id);
        }

        protected void Volver()
        {
            Navigation.NavigateTo("/pagos");
        }
        protected async Task Eliminar()
        {
            await PagoService.EliminarPagoAsync(Id);
            Navigation.NavigateTo("/pagos");
        }


    }
}
