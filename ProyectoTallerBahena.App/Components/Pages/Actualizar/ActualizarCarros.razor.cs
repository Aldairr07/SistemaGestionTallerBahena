using Microsoft.AspNetCore.Components;
using ProyectoTallerBahena.Shared.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.App.Components.Pages.Actualizar
{
    public partial class ActualizarCarros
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

        protected async Task GuardarCambios()
        {
            await CarroService.ActualizarCarroAsync(Carro);
            Navigation.NavigateTo("/carros");
        }

        protected void Cancelar()
        {
            Navigation.NavigateTo("/carros");
        }


    }
}
