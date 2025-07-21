using Microsoft.AspNetCore.Components;
using ProyectoTallerBahena.Shared.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.App.Components.Pages.DatosBusqueda
{
    public partial class DatosCarros
    {
        [Parameter]
        public int Id { get; set; }

        [Inject]
        public ICarroService CarroService { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }

        protected Carro Carro { get; set; }
        protected override async Task OnInitializedAsync()
        {
            Carro = await CarroService.ObtenerCarroPorIdAsync(Id);
        }

        protected void Volver()
        {
            Navigation.NavigateTo("/carros");
        }
        protected async Task Eliminar()
        {
            await CarroService.EliminarCarroAsync(Id);
            Navigation.NavigateTo("/carros");
        }


    }
}
