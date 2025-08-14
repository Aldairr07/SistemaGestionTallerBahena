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
    public partial class DatosEmpleados
    {
        [Parameter]
        public int Id { get; set; }

        [Inject]
        public IEmpleadoService EmpleadoService { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }

        [Inject] 
        public PdfService PdfService { get; set; }

        [Inject]
        public IJSRuntime JS {  get; set; }
        protected Empleado Empleado { get; set; }
        protected override async Task OnInitializedAsync()
        {
            Empleado = await EmpleadoService.ObtenerEmpleadoPorIdAsync(Id);
        }

        protected void Volver()
        {
            Navigation.NavigateTo("/empleados");
        }
        protected async Task Eliminar()
        {
            var resultado = await JS.InvokeAsync<JsonElement>("mostrarConfirmacionEliminacion");
            if (resultado.TryGetProperty("isConfirmed", out JsonElement isConfirmedProp))
            {
                bool isConfirmed = isConfirmedProp.GetBoolean();

                if (isConfirmed)
                {

                    await EmpleadoService.EliminarEmpleadoAsync(Id);
                    Navigation.NavigateTo("/empleados");
                    await JS.InvokeVoidAsync("mostrarAlertaSimple", "Eliminado", "El registro fue eliminado correctamente", "success");
                }
            }
        }

        protected async Task GenerarPdf()
        {
            if (Empleado is null) return;
            var pdfBytes = PdfService.GenerarPdfEmpleado(Empleado);
            using var streamRef = new DotNetStreamReference(new MemoryStream(pdfBytes));
            await JS.InvokeVoidAsync("downloadFileFromStream", $"Empleado_{Empleado.Nombre}.pdf", streamRef);
        }


    }
}
