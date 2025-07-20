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
    public partial class AgregarEmpleado
    {
        [SupplyParameterFromForm]
        public Empleado Empleado { get; set; }
        [Inject]
        public IEmpleadoService EmpleadoService { get; set; }
        protected string Message = string.Empty;
        protected bool IsSaved = false;


        protected override void OnInitialized()
        {
            this.Empleado ??= new();
        }

        private async Task OnSubmit()
        {
            await EmpleadoService.CrearEmpleadoAsync(this.Empleado);
            this.Message = "Guardado con exito";
            this.IsSaved = true;
        }

    }
}
