using Microsoft.AspNetCore.Components;
using ProyectoTallerBahena.App.Contracts.Services;
using ProyectoTallerBahena.Shared.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.App.Components.Pages
{
    public partial class AgregarMarca
    {
        [SupplyParameterFromForm]
        public Marca Marca { get; set; }
        [Inject]
        public IMarcaService MarcaService { get; set; }
        protected string Message = string.Empty;
        protected bool IsSaved = false;

        protected override void OnInitialized()
        {
            this.Marca ??= new();
        }

        private async Task OnSubmit()
        {
            await MarcaService.CrearMarcaAsync(this.Marca);
            this.Message = "GUARDADO CON EXITO";
            this.IsSaved = true;
        }
    }
}
