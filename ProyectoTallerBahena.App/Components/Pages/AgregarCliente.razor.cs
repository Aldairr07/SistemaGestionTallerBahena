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
    public partial class AgregarCliente
    {
        [SupplyParameterFromForm]
        public Cliente Cliente { get; set; }
        //[SupplyParameterFromForm]
        //public Carro Carro { get; set; }
        [Inject]
        public IClienteService ClientesService { get; set; }
        //[Inject]
        //public ICarroService CarroService { get; set; }
        protected string Message = string.Empty;
        protected bool IsSaved = false;

        protected override void OnInitialized()
        {
            this.Cliente ??= new();
            //this.Carro ??= new();
        }

        private async Task OnSubmit()
        {
            await ClientesService.CrearClienteAsync(this.Cliente);
            //await CarroService.CrearCarroAsync(this.Carro);
            this.Message = "Agregado Con Exito";
            this.IsSaved = true;

        }

    }

}

