using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using ProyectoTallerBahena.App.Contracts.Services;
using ProyectoTallerBahena.App.Services;
using ProyectoTallerBahena.Shared.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.App.Components.Pages.DatosBusqueda
{
    public partial class DatosClientes
    {
        [Parameter]
        public int Id { get; set; }

        [Inject]
        public PdfService PdfService { get; set; } // Inyecta nuestro nuevo servicio

        [Inject]
        public IClienteService ClienteService { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }
        [Inject]
        public IJSRuntime JS {  get; set; }
        protected Cliente Cliente { get; set; }
        protected override async Task OnInitializedAsync()
        {
            Cliente = await ClienteService.ObtenerClientePorIdAsync(Id);
        }

        protected void Volver()
        {
            Navigation.NavigateTo("/clientes");
        }
        protected async Task Eliminar()
        {
            var resultado = await JS.InvokeAsync<JsonElement>("mostrarConfirmacionEliminacion");
            if (resultado.TryGetProperty("isConfirmed", out JsonElement isConfirmedProp))
            {
                bool isConfirmed = isConfirmedProp.GetBoolean();

                if (isConfirmed)
                {

                    await ClienteService.EliminarClienteAsync(Id);
                    Navigation.NavigateTo("/clientes");
                    await JS.InvokeVoidAsync("mostrarAlertaSimple", "Eliminado", "El registro fue eliminado correctamente", "success");
                }
            }

        }

        protected async Task GenerarPdf()
        {
            // 1. Llama al servicio para generar el PDF en memoria
            var pdfBytes = PdfService.GenerarPdfCliente(Cliente);

            // 2. Crea un stream a partir de los bytes
            var stream = new MemoryStream(pdfBytes);
            using var streamRef = new DotNetStreamReference(stream: stream);

            // 3. Llama al helper de JS para iniciar la descarga
            await JS.InvokeVoidAsync("downloadFileFromStream", $"Cliente_{Cliente.Nombre}.pdf", streamRef);
        }

        protected void Agregarcarro()
        {
            Navigation.NavigateTo($"/agregarcarro/{Cliente.Id}");
        }
        protected void Agregarpago()
        {
            Navigation.NavigateTo($"/agregarpago/{Cliente.Id}");
        }

        protected void Agregarservicio()
        {
            Navigation.NavigateTo($"/agregarservicios/{Cliente.Id}");
        }

    }
}
