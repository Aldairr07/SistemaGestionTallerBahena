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
    public partial class ActualizarRefaccionaria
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

        protected async Task GuardarCambios()
        {
            await RefaccionariaService.ActualizarRefaccionariaAsync(Refaccionaria);
            Navigation.NavigateTo("/refaccionarias");
        }

        protected void Cancelar()
        {
            Navigation.NavigateTo("/refaccionarias");
        }
    }
}
