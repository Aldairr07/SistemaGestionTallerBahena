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
    public partial class DatosPago
    {
        [Parameter]
        public int Id { get; set; }

        [Inject]
        public IPagoService PagoService { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }

        [Inject] 
        public PdfService PdfService { get; set; }

        [Inject]
        public IJSRuntime JS {  get; set; }
        protected Pago Pago { get; set; }
        protected override async Task OnInitializedAsync()
        {
            Pago = await PagoService.ObtenerPagoPorIdAsync(Id);
        }

        protected void Volver()
        {
            Navigation.NavigateTo("/pagos");
        }
        protected async Task Eliminar()
        {
            var resultado = await JS.InvokeAsync<JsonElement>("mostrarConfirmacionEliminacion");
            if (resultado.TryGetProperty("isConfirmed", out JsonElement isConfirmedProp))
            {
                bool isConfirmed = isConfirmedProp.GetBoolean();

                if (isConfirmed)
                {

                    await PagoService.EliminarPagoAsync(Id);
                    Navigation.NavigateTo("/pagos");
                    await JS.InvokeVoidAsync("mostrarAlertaSimple", "Eliminado", "El registro fue eliminado correctamente", "success");
                }
            }

        }

        protected async Task GenerarPdf()
        {
            if (Pago is null) return;
            var pdfBytes = PdfService.GenerarPdfPago(Pago);
            using var streamRef = new DotNetStreamReference(new MemoryStream(pdfBytes));
            await JS.InvokeVoidAsync("downloadFileFromStream", $"Pago_{Pago.Id}.pdf", streamRef);
        }


    }
}
