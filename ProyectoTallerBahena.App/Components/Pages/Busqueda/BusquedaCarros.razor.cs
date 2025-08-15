using Microsoft.AspNetCore.Components;
using ProyectoTallerBahena.Shared.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.App.Components.Pages.Busqueda
{
    public partial class BusquedaCarros
    {

        protected List<Carro> Carros { get; set; }

        [Inject]
        public ICarroService CarroService { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }
        protected string Busqueda { get; set; } = string.Empty;

        protected List<Carro> CarrosFiltrados => string.IsNullOrWhiteSpace(Busqueda)
            ? Carros
            : Carros
                .Where(e => e.Modelo.Contains(Busqueda, StringComparison.OrdinalIgnoreCase))
                .ToList();
        protected override async Task OnInitializedAsync()
        {
            Carros = (await CarroService.ObtenerCarrosAsync()).ToList();
        }

        protected void IrADetalles(int id)
        {
            Navigation.NavigateTo($"/carros/detalles/{id}");
        }

        protected void IrAEditar(int id)
        {
            Navigation.NavigateTo($"/carros/editar/{id}");
        }

        protected void Volver()
        {
            Navigation.NavigateTo("/control");
        }

    }
}