using Microsoft.AspNetCore.Components;
using ProyectoTallerBahena.App.Contracts.Services;
using ProyectoTallerBahena.Shared.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.App.Components.Pages.Actualizar
{
    public partial class ActualizarCliente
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

        protected async Task GuardarCambios()
        {
            await ClienteService.ActualizarClienteAsync(Cliente);
            Navigation.NavigateTo("/clientes");
        }

        protected void Cancelar()
        {
            Navigation.NavigateTo("/clientes");
        }


    }
}
