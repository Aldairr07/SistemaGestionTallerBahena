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
    public partial class BusquedaMarca
    {

        protected List<Marca> Marcas { get; set; }

        [Inject]
        public IMarcaService MarcaService { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }

        protected override async Task OnInitializedAsync()
        {
            Marcas = (await MarcaService.ObtenerMarcasAsync()).ToList();
        }

        protected void IrADetalles(int id)
        {
            Navigation.NavigateTo($"/marcas/detalles/{id}");
        }

        protected void IrAEditar(int id)
        {
            Navigation.NavigateTo($"/marcas/editar/{id}");
        }
        protected void Volver()
        {
            Navigation.NavigateTo("/control");
        }

    }
}
