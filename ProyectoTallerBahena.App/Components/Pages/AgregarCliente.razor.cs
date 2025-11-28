using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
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
        [Inject]
        public IClienteService ClientesService { get; set; }
        [Inject]
        public IJSRuntime JS { get; set; }
        protected bool IsSaved = false;
        [Inject]
        public NavigationManager Navigation { get; set; }

        protected override void OnInitialized()
        {
            this.Cliente ??= new();
            Cliente.FechaNacimiento = DateOnly.FromDateTime(DateTime.Today);
        }

        private async Task OnSubmit()
        {
            await ErrorService.ManejarError(async () =>
            {

                // Traer lista de clientes existentes
                var clientesExistentes = await ClientesService.ObtenerClientesAsync();

                // Validar correo duplicado
                if (!string.IsNullOrWhiteSpace(Cliente.Email) &&
                    clientesExistentes.Any(c => c.Email != null &&
                                                c.Email.Equals(Cliente.Email, StringComparison.OrdinalIgnoreCase)))
                {
                    await JS.InvokeVoidAsync("mostrarAlertaSimple", "Error", "El correo ya está registrado con otro cliente", "error");
                    return;
                }

                // Validar teléfono duplicado
                if (!string.IsNullOrWhiteSpace(Cliente.Telefono) &&
                    clientesExistentes.Any(c => c.Telefono != null &&
                                                c.Telefono.Equals(Cliente.Telefono, StringComparison.OrdinalIgnoreCase)))
                {
                    await JS.InvokeVoidAsync("mostrarAlertaSimple", "Error", "El teléfono ya está registrado con otro cliente", "error");
                    return;
                }

                // Validar RFC duplicado
                if (!string.IsNullOrWhiteSpace(Cliente.RFC) &&
                    clientesExistentes.Any(c => c.RFC != null &&
                                                c.RFC.Equals(Cliente.RFC, StringComparison.OrdinalIgnoreCase)))
                {
                    await JS.InvokeVoidAsync("mostrarAlertaSimple", "Error", "El RFC ya está registrado con otro cliente", "error");
                    return;
                }

                await ClientesService.CrearClienteAsync(this.Cliente);
                this.IsSaved = true;
                await JS.InvokeVoidAsync("mostrarAlertaSimple", "Agregado", "Registro Agregado Con Éxito", "success");
                Navigation.NavigateTo("/");
            });

        }

    }

}

