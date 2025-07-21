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
    public partial class DatosClientes
    {
        [Parameter]
        public int Id { get; set; }

        [Inject]
        public IClienteService ClienteService { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }

        protected Cliente Cliente { get; set; }
        protected override async Task OnInitializedAsync()
        {
            Cliente = await ClienteService.ObtenerClientePorIdAsync(Id);
        }

        protected void Volver()
        {
            Navigation.NavigateTo("/clientes");
        }
        protected async Task Eliminar()
        {
            await ClienteService.EliminarClienteAsync(Id);
            Navigation.NavigateTo("/clientes");
        }


    }
}
