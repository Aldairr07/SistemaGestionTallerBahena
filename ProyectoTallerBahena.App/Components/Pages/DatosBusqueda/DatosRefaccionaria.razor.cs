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
    public partial class DatosRefaccionaria
    {
        [Parameter]
        public int Id { get; set; }

        [Inject]
        public IRefaccionariaService RefaccionariaService { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }

        [Inject] 
        public PdfService PdfService { get; set; }

        [Inject]
        IJSRuntime JS {  get; set; }
        protected Refaccionaria Refaccionaria { get; set; }
        protected override async Task OnInitializedAsync()
        {
            Refaccionaria = await RefaccionariaService.ObtenerRefaccionariaPorIdAsync(Id);
        }

        protected void Volver()
        {
            Navigation.NavigateTo("/refaccionarias");
        }
        protected async Task Eliminar()
        {
            var resultado = await JS.InvokeAsync<JsonElement>("mostrarConfirmacionEliminacion");
            if (resultado.TryGetProperty("isConfirmed", out JsonElement isConfirmedProp))
            {
                bool isConfirmed = isConfirmedProp.GetBoolean();

                if (isConfirmed)
                {

                    await RefaccionariaService.EliminarRefaccionariaAsync(Id);
                    Navigation.NavigateTo("/refaccionarias");
                    await JS.InvokeVoidAsync("mostrarAlertaSimple", "Eliminado", "El registro fue eliminado correctamente", "success");
                }
            }

        }

        protected async Task GenerarPdf()
        {
            if (Refaccionaria is null) return;
            var pdfBytes = PdfService.GenerarPdfRefaccionaria(Refaccionaria);
            using var streamRef = new DotNetStreamReference(new MemoryStream(pdfBytes));
            await JS.InvokeVoidAsync("downloadFileFromStream", $"Refaccionaria_{Refaccionaria.Nombre}.pdf", streamRef);
        }

    }
}
