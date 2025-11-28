using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using ProyectoTallerBahena.App.Contracts.Services;
using ProyectoTallerBahena.Shared.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.App.Components.Pages.Actualizar
{
    public partial class ActualizarCliente
    {
        [Parameter]
        public int Id { get; set; }

        [Inject]
        public IClienteService ClienteService { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }

        protected Cliente Cliente { get; set; }
        [Inject]
        public IJSRuntime JS { get; set; }
        private Cliente copiaOriginal;
        protected override async Task OnInitializedAsync()
        {
            Cliente = await ClienteService.ObtenerClientePorIdAsync(Id);

            copiaOriginal = new Cliente
            {
                    Id = Cliente.Id,
                    Nombre = Cliente.Nombre,
                    Telefono = Cliente.Telefono,
                    Email = Cliente.Email,
                    RFC = Cliente.RFC,
                    FechaNacimiento = Cliente.FechaNacimiento,
            };
                                           
        }

        protected async Task GuardarCambios()
        {
            await ErrorService.ManejarError(async () =>
            {

                var resultado = await JS.InvokeAsync<JsonElement>("mostrarConfirmacionActualizacion");
                if (resultado.TryGetProperty("isConfirmed", out JsonElement isConfirmedProp))
                {
                    bool isConfirmed = isConfirmedProp.GetBoolean();

                    if (isConfirmed)
                    {
                        // Obtener todos los clientes para validar duplicados
                        var clientes = await ClienteService.ObtenerClientesAsync();

                        //Teléfono no duplicado
                        if (clientes.Any(c => c.Id != Cliente.Id && c.Telefono == Cliente.Telefono))
                        {
                            await JS.InvokeVoidAsync("mostrarAlertaSimple", "Error", "El teléfono ya está registrado con otro cliente.", "error");
                            return;
                        }

                        // RFC no duplicado
                        if (clientes.Any(c => c.Id != Cliente.Id && c.RFC == Cliente.RFC))
                        {
                            await JS.InvokeVoidAsync("mostrarAlertaSimple", "Error", "El RFC ya está registrado con otro cliente.", "error");
                            return;
                        }

                        // Correo no duplicado (si no es null ni vacío)
                        if (!string.IsNullOrWhiteSpace(Cliente.Email) &&
                            clientes.Any(c => c.Id != Cliente.Id && c.Email == Cliente.Email))
                        {
                            await JS.InvokeVoidAsync("mostrarAlertaSimple", "Error", "El correo ya está registrado con otro cliente.", "error");
                            return;
                        }


                        await ClienteService.ActualizarClienteAsync(Cliente);
                        Navigation.NavigateTo("/clientes");

                        await JS.InvokeVoidAsync("mostrarAlertaSimple", "Actualizado", "El registro fue actualizado correctamente", "success");
                    }
                }
            });
        }

        protected void Cancelar()
        {
            Cliente.Nombre = copiaOriginal.Nombre;
            Cliente.Email = copiaOriginal.Email;
            Cliente.Telefono = copiaOriginal.Telefono;
            Cliente.RFC = copiaOriginal.RFC;
            Cliente.FechaNacimiento = copiaOriginal.FechaNacimiento;
            Navigation.NavigateTo("/clientes");
        }


    }
}
