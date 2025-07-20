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
    public partial class ActualizarMarca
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

        protected async Task GuardarCambios()
        {
            await MarcaService.ActualizarMarcaAsync(Marca);
            Navigation.NavigateTo("/marcas");
        }

        protected void Cancelar()
        {
            Navigation.NavigateTo("/marcas");
        }

    }
}
