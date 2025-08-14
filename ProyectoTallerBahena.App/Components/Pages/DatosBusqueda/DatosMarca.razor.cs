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
    public partial class DatosMarca
    {
        [Parameter]
        public int Id { get; set; }

        [Inject]
        public IMarcaService MarcaService { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }

        [Inject] 
        public PdfService PdfService { get; set; }

        [Inject]
        public IJSRuntime JS {  get; set; }
        protected Marca Marca { get; set; }
        protected override async Task OnInitializedAsync()
        {
            Marca = await MarcaService.ObtenerMarcaPorIdAsync(Id);
        }

        protected void Volver()
        {
            Navigation.NavigateTo("/marcas");
        }
        protected async Task Eliminar()
        {
            var resultado = await JS.InvokeAsync<JsonElement>("mostrarConfirmacionEliminacion");
            if (resultado.TryGetProperty("isConfirmed", out JsonElement isConfirmedProp))
            {
                bool isConfirmed = isConfirmedProp.GetBoolean();

                if (isConfirmed)
                {

                    await MarcaService.EliminarMarcaAsync(Id);
                    Navigation.NavigateTo("/marcas");
                    await JS.InvokeVoidAsync("mostrarAlertaSimple", "Eliminado", "El registro fue eliminado correctamente", "success");
                }
            }

        }

        protected async Task GenerarPdf()
        {
            if (Marca is null) return;
            var pdfBytes = PdfService.GenerarPdfMarca(Marca);
            using var streamRef = new DotNetStreamReference(new MemoryStream(pdfBytes));
            await JS.InvokeVoidAsync("downloadFileFromStream", $"Marca_{Marca.Nombre}.pdf", streamRef);
        }

    }
}
