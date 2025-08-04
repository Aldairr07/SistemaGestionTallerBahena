using Microsoft.AspNetCore.Components;
using ProyectoTallerBahena.App.Contracts.Repositories;
using ProyectoTallerBahena.App.Contracts.Services;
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
        public IClienteService ClienteService { get; set; }   
        [Inject]
        public NavigationManager Navigation { get; set; }

        protected Carro Carro { get; set; }
        public List<Cliente> Cliente { get; set; } = [];
        protected override async Task OnInitializedAsync()
        {
            Carro = await CarroService.ObtenerCarroPorIdAsync(Id);
            Cliente =( await ClienteService.ObtenerClientesAsync()).ToList();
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
