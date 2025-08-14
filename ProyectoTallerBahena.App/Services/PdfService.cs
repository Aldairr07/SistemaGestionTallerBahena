using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProyectoTallerBahena.Shared.Domain;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace ProyectoTallerBahena.App.Services
{
    public class PdfService
    {
        public byte[] GenerarPdfCliente(Cliente cliente)
        {
            // Genera el documento PDF y lo devuelve como un arreglo de bytes
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(50);
                    page.Header().Text($"Detalles del Cliente: {cliente.Nombre}").SemiBold().FontSize(20);

                    page.Content().Column(col =>
                    {
                        col.Spacing(10);
                        col.Item().Text($"Nombre: {cliente.Nombre}");
                        col.Item().Text($"Teléfono: {cliente.Telefono}");
                        col.Item().Text($"Email: {cliente.Email}");
                        col.Item().Text($"RFC: {cliente.RFC}");
                        col.Item().Text($"Fecha de Nacimiento: {cliente.FechaNacimiento:dd/MM/yyyy}");
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Página ");
                        x.CurrentPageNumber();
                    });
                });
            }).GeneratePdf();
        }

        // Aquí agregarías más métodos como GenerarPdfServicio(Servicio servicio), etc.
    }
}
