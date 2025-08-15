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
    public partial class BusquedaCliente
    {
        protected List<Cliente> Clientes { get; set; }

        [Inject]
        public IClienteService ClienteService { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }
        protected string Busqueda { get; set; } = string.Empty;

        protected List<Cliente> ClientesFiltrados => string.IsNullOrWhiteSpace(Busqueda)
            ? Clientes
            : Clientes
                .Where(e => e.Nombre.Contains(Busqueda, StringComparison.OrdinalIgnoreCase))
                .ToList();
        protected override async Task OnInitializedAsync()
        {
            Clientes = (await ClienteService.ObtenerClientesAsync()).ToList();
        }

        protected void IrADetalles(int id)
        {
            Navigation.NavigateTo($"/clientes/detalles/{id}");
        }

        protected void IrAEditar(int id)
        {
            Navigation.NavigateTo($"/clientes/editar/{id}");
        }
        protected void Volver()
        {
            Navigation.NavigateTo("/control");
        }

    }
}
