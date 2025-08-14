using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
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
    public partial class DatosCarros
    {
        [Parameter]
        public int Id { get; set; }

        [Inject]
        public ICarroService CarroService { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }

        [Inject] 
        public PdfService PdfService { get; set; }
        [Inject]
        public IJSRuntime JS {  get; set; }
        protected Carro Carro { get; set; }
        protected override async Task OnInitializedAsync()
        {
            Carro = await CarroService.ObtenerCarroPorIdAsync(Id);
        }

        protected void Volver()
        {
            Navigation.NavigateTo("/carros");
        }
        protected async Task Eliminar()
        {
            var resultado = await JS.InvokeAsync<JsonElement>("mostrarConfirmacionEliminacion");
            if (resultado.TryGetProperty("isConfirmed", out JsonElement isConfirmedProp))
            {
                bool isConfirmed = isConfirmedProp.GetBoolean();

                if (isConfirmed)
                {
                  
                        await CarroService.EliminarCarroAsync(Id);
                        Navigation.NavigateTo("/carros");

                    await JS.InvokeVoidAsync("mostrarAlertaSimple", "Eliminado", "El registro fue eliminado correctamente", "success");
                }
            }
        }

        protected async Task GenerarPdf()
        {
            if (Carro is null) return;
            var pdfBytes = PdfService.GenerarPdfCarro(Carro);
            using var streamRef = new DotNetStreamReference(new MemoryStream(pdfBytes));
            await JS.InvokeVoidAsync("downloadFileFromStream", $"Carro_{Carro.Modelo}.pdf", streamRef);
        }


    }
}
