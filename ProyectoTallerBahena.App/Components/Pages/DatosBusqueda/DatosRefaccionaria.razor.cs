using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using ProyectoTallerBahena.App.Contracts.Services;
using ProyectoTallerBahena.Shared.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.App.Components.Pages.DatosBusqueda
{
    public partial class DatosRefaccionaria
    {
        [Parameter]
        public int Id { get; set; }

        [Inject]
        public IRefaccionariaService RefaccionariaService { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }

        protected Refaccionaria Refaccionaria { get; set; }
        protected override async Task OnInitializedAsync()
        {
            Refaccionaria = await RefaccionariaService.ObtenerRefaccionariaPorIdAsync(Id);
        }

        protected void Volver()
        {
            Navigation.NavigateTo("/refaccionarias");
        }
        protected async Task Eliminar()
        {
            await RefaccionariaService.EliminarRefaccionariaAsync(Id);
            Navigation.NavigateTo("/refaccionarias");
        }

    }
}
