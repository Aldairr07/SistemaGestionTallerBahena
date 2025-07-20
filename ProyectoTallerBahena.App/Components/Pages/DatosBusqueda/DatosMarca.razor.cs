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
    public partial class DatosMarca
    {
        [Parameter]
        public int Id { get; set; }

        [Inject]
        public IMarcaService MarcaService { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }

        protected Marca Marca { get; set; }
        protected override async Task OnInitializedAsync()
        {
            Marca = await MarcaService.ObtenerMarcaPorIdAsync(Id);
        }

        protected void Volver()
        {
            Navigation.NavigateTo("/marcas");
        }
        protected async Task Eliminar()
        {
            await MarcaService.EliminarMarcaAsync(Id);
            Navigation.NavigateTo("/marcas");
        }

    }
}
