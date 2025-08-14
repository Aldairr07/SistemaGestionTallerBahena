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
    public partial class DatosServicios
    {
        [Parameter]
        public int Id { get; set; }

        [Inject]
        public IServicioService ServicioService { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }

        [Inject] 
        public PdfService PdfService { get; set; }

        [Inject]
        public IJSRuntime JS {  get; set; }
        protected Servicio Servicio { get; set; }
        protected override async Task OnInitializedAsync()
        {
            Servicio = await ServicioService.ObtenerServicioPorIdAsync(Id);
        }

        protected void Volver()
        {
            Navigation.NavigateTo("/servicios");
        }
        protected async Task Eliminar()
        {
            var resultado = await JS.InvokeAsync<JsonElement>("mostrarConfirmacionEliminacion");
            if (resultado.TryGetProperty("isConfirmed", out JsonElement isConfirmedProp))
            {
                bool isConfirmed = isConfirmedProp.GetBoolean();

                if (isConfirmed)
                {

                    await ServicioService.EliminarServicioAsync(Id);
                    Navigation.NavigateTo("/servicios");
                    await JS.InvokeVoidAsync("mostrarAlertaSimple", "Eliminado", "El registro fue eliminado correctamente", "success");
                }
            }

        }

        protected async Task GenerarPdf()
        {
            if (Servicio is null) return;
            var pdfBytes = PdfService.GenerarPdfServicio(Servicio);
            using var streamRef = new DotNetStreamReference(new MemoryStream(pdfBytes));
            await JS.InvokeVoidAsync("downloadFileFromStream", $"Servicio_{Servicio.Nombre}.pdf", streamRef);
        }



    }
}
