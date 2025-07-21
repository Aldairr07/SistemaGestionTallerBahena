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
    public partial class AgregarCarro
    {
        [SupplyParameterFromForm]
        public Carro Carro { get; set; }
        [Inject]
        public ICarroService CarroService { get; set; }
        [Inject]    
        public IClienteService ClienteService { get; set; }
        public List<Cliente> Cliente { get; set; } = [];
        protected string Message = string.Empty;
        protected bool IsSaved = false;

        protected override void OnInitialized()
        {
            this.Carro ??= new();
        }

        private async Task OnSubmit()
        {
            await CarroService.CrearCarroAsync(this.Carro);
            this.Message = "GUARDADO CON EXITO";
            this.IsSaved = true;
        }
        protected override async Task OnInitializedAsync()
        {
            this.Cliente = (await ClienteService.ObtenerClientesAsync()).ToList();
        }
    }
}
