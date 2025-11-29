using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using Microsoft.Maui.ApplicationModel.Communication;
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
        private IBrowserFile PdfFile;
        private string PdfNombre;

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
        protected async Task EnviarPdfAlCorreo(string correo)
        {
            try
            {
                // 1. Generar PDF igual que tu botón "Generar PDF"
                var pdfBytes = PdfService.GenerarPdfCliente(Cliente);

                // 2. Guardarlo en el dispositivo
                string folder = FileSystem.AppDataDirectory;
                string filePath = Path.Combine(folder, $"Cliente_{Cliente.Nombre}.pdf");
                await File.WriteAllBytesAsync(filePath, pdfBytes);

                // 3. Crear correo
                var email = new EmailMessage
                {
                    Subject = $"Historial completo del Cliente: {Cliente.Nombre}",
                    Body = "Adjunto encontrará el PDF con los detalles de su Historial completo.",
                    To = new List<string> { correo }
                };

                email.Attachments.Add(new EmailAttachment(filePath));

                // 4. Abrir app de correo (Gmail/Outlook)
                await Email.ComposeAsync(email);
            }
            catch (Exception ex)
            {
                await JS.InvokeVoidAsync("Swal.fire", new
                {
                    title = "Error al enviar",
                    text = ex.Message,
                    icon = "error"
                });
            }
        }
        private async Task OnFileSelected(InputFileChangeEventArgs e)
        {
            PdfFile = e.File;
            PdfNombre = PdfFile.Name;

            if (PdfFile.Size > 5 * 1024 * 1024)
            {
                await JS.InvokeVoidAsync("Swal.fire", new
                {
                    title = "Archivo demasiado grande",
                    text = "El PDF no puede superar los 5 MB.",
                    icon = "error"
                });

                PdfFile = null;
                PdfNombre = null;
            }
        }
        private async Task<byte[]> ConvertirPdfSubidoABytes()
        {
            if (PdfFile == null)
                return null;

            using var stream = PdfFile.OpenReadStream(10 * 1024 * 1024); // 10 MB máximo
            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms);
            return ms.ToArray();
        }
        protected async Task EnviarPdfSubido(string correo)
        {
            if (PdfFile == null)
            {
                await JS.InvokeVoidAsync("Swal.fire", new
                {
                    title = "Error",
                    text = "Debes seleccionar un PDF primero.",
                    icon = "error"
                });
                return;
            }

            try
            {
                var pdfBytes = await ConvertirPdfSubidoABytes();

                string folder = FileSystem.AppDataDirectory;
                string filePath = Path.Combine(folder, PdfNombre);
                await File.WriteAllBytesAsync(filePath, pdfBytes);

                var email = new EmailMessage
                {
                    Subject = "Documento solicitado",
                    Body = "Adjunto encontrarás el PDF que seleccionaste.",
                    To = new List<string> { correo }
                };

                email.Attachments.Add(new EmailAttachment(filePath));

                await Email.ComposeAsync(email);
            }
            catch (Exception ex)
            {
                await JS.InvokeVoidAsync("Swal.fire", new
                {
                    title = "Error",
                    text = ex.Message,
                    icon = "error"
                });
            }
        }

    }
}
