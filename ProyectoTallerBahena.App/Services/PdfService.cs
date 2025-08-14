using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProyectoTallerBahena.Shared.Domain;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using QuestPDF.Helpers;

namespace ProyectoTallerBahena.App.Services
{
    public class PdfService
    {
        // --- MÉTODOS PÚBLICOS PARA GENERAR CADA PDF ---

        public byte[] GenerarPdfCliente(Cliente cliente) => GenerarDocumento("Detalles del Cliente", c => ContenidoCliente(c, cliente));
        public byte[] GenerarPdfCarro(Carro carro) => GenerarDocumento("Detalles del Carro", c => ContenidoCarro(c, carro));
        public byte[] GenerarPdfEmpleado(Empleado empleado) => GenerarDocumento("Detalles del Empleado", c => ContenidoEmpleado(c, empleado));
        public byte[] GenerarPdfServicio(Servicio servicio) => GenerarDocumento("Detalles del Servicio", c => ContenidoServicio(c, servicio));
        public byte[] GenerarPdfMarca(Marca marca) => GenerarDocumento("Detalles de la Marca", c => ContenidoMarca(c, marca));
        public byte[] GenerarPdfPago(Pago pago) => GenerarDocumento("Detalles del Pago", c => ContenidoPago(c, pago));
        public byte[] GenerarPdfProducto(Producto producto) => GenerarDocumento("Detalles del Producto", c => ContenidoProducto(c, producto));
        public byte[] GenerarPdfRefaccionaria(Refaccionaria refaccionaria) => GenerarDocumento("Detalles de la Refaccionaria", c => ContenidoRefaccionaria(c, refaccionaria));

        // --- MÉTODO GENÉRICO PARA LA ESTRUCTURA DEL DOCUMENTO ---

        private byte[] GenerarDocumento(string titulo, Action<QuestPDF.Infrastructure.IContainer> contenido)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(50);
                    page.Header().Element(c => Cabecera(c, titulo));
                    page.Content().Element(contenido);
                    page.Footer().Element(PieDePagina);
                });
            }).GeneratePdf();
        }

        // --- COMPONENTES DE DISEÑO REUTILIZABLES (CORREGIDOS) ---

        private void Cabecera(QuestPDF.Infrastructure.IContainer container, string titulo)
        {
            container.Row(row =>
            {
                row.RelativeItem().Column(col =>
                {
                    // Se agrega espaciado a la columna para separar los elementos
                    col.Spacing(5);

                    col.Item().Text(titulo).SemiBold().FontSize(24).FontColor(QuestPDF.Helpers.Colors.Blue.Medium);
                    col.Item().Text($"Fecha de Emisión: {DateTime.Now:dd/MM/yyyy HH:mm}");

                    // El espaciado de la columna maneja el margen, ya no se necesita .MarginTop()
                    col.Item().LineHorizontal(1);
                });
            });
        }

        private void PieDePagina(QuestPDF.Infrastructure.IContainer container)
        {
            // Se utiliza la sintaxis moderna para el texto centrado
            container.AlignCenter().Text(text =>
            {
                text.AlignCenter();
                text.Span("Página ");
                text.CurrentPageNumber();
                text.Span(" de ");
                text.TotalPages();
            });
        }

        // --- MÉTODOS DE CONTENIDO ESPECÍFICOS (CON SINTAXIS MODERNA) ---

        private void ContenidoCliente(QuestPDF.Infrastructure.IContainer container, Cliente cliente)
        {
            container.PaddingVertical(20).Column(col =>
            {
                col.Spacing(10);
                col.Item().Text(text => { text.Span("Nombre: ").SemiBold(); text.Span(cliente.Nombre); });
                col.Item().Text(text => { text.Span("Teléfono: ").SemiBold(); text.Span(cliente.Telefono); });
                col.Item().Text(text => { text.Span("Email: ").SemiBold(); text.Span(cliente.Email); });
                col.Item().Text(text => { text.Span("RFC: ").SemiBold(); text.Span(cliente.RFC); });
                col.Item().Text(text => { text.Span("Fecha de Nacimiento: ").SemiBold(); text.Span($"{cliente.FechaNacimiento:dd/MM/yyyy}"); });
            });
        }

        private void ContenidoCarro(QuestPDF.Infrastructure.IContainer container, Carro carro)
        {
            container.PaddingVertical(20).Column(col =>
            {
                col.Spacing(10);
                col.Item().Text(text => { text.Span("Modelo: ").SemiBold(); text.Span(carro.Modelo); });
                col.Item().Text(text => { text.Span("Marca: ").SemiBold(); text.Span(carro.Marca); });
                col.Item().Text(text => { text.Span("Año: ").SemiBold(); text.Span(carro.Año.ToString()); });
                col.Item().Text(text => { text.Span("Propietario: ").SemiBold(); text.Span(carro.Cliente?.Nombre ?? "No asignado"); });
            });
        }

        private void ContenidoEmpleado(QuestPDF.Infrastructure.IContainer container, Empleado empleado)
        {
            container.PaddingVertical(20).Column(col =>
            {
                col.Spacing(10);
                col.Item().Text(text => { text.Span("Nombre: ").SemiBold(); text.Span(empleado.Nombre); });
                col.Item().Text(text => { text.Span("Fecha de Nacimiento: ").SemiBold(); text.Span($"{empleado.FechaNacimiento:dd/MM/yyyy}"); });
                col.Item().Text(text => { text.Span("Género: ").SemiBold(); text.Span(empleado.Sexo.ToString()); });
            });
        }

        private void ContenidoMarca(QuestPDF.Infrastructure.IContainer container, Marca marca)
        {
            container.PaddingVertical(20).Column(col =>
            {
                col.Item().Text(text => { text.Span("Nombre: ").SemiBold(); text.Span(marca.Nombre); });
            });
        }

        private void ContenidoPago(QuestPDF.Infrastructure.IContainer container, Pago pago)
        {
            container.PaddingVertical(20).Column(col =>
            {
                col.Spacing(10);
                col.Item().Text(text => { text.Span("Monto: ").SemiBold(); text.Span($"${pago.Monto:N2}"); });
                col.Item().Text(text => { text.Span("Anticipo: ").SemiBold(); text.Span($"${pago.Anticipo:N2}"); });
                col.Item().Text(text => { text.Span("Fecha de Pago: ").SemiBold(); text.Span($"{pago.FechaPago:dd/MM/yyyy}"); });
                col.Item().Text(text => { text.Span("Cliente: ").SemiBold(); text.Span(pago.Cliente?.Nombre ?? "N/A"); });
                col.Item().Text(text => { text.Span("Servicio: ").SemiBold(); text.Span(pago.Servicio?.Nombre ?? "N/A"); });
            });
        }

        private void ContenidoProducto(QuestPDF.Infrastructure.IContainer container, Producto producto)
        {
            container.PaddingVertical(20).Column(col =>
            {
                col.Spacing(10);
                col.Item().Text(text => { text.Span("Nombre: ").SemiBold(); text.Span(producto.Nombre); });
                col.Item().Text(text => { text.Span("Categoría: ").SemiBold(); text.Span(producto.Categoria.ToString()); });
                col.Item().Text(text => { text.Span("Precio: ").SemiBold(); text.Span($"${producto.Precio:N2}"); });
                col.Item().Text(text => { text.Span("Marca: ").SemiBold(); text.Span(producto.Marca?.Nombre ?? "N/A"); });
                col.Item().Text(text => { text.Span("Refaccionaria: ").SemiBold(); text.Span(producto.Refaccionaria?.Nombre ?? "N/A"); });
            });
        }

        private void ContenidoRefaccionaria(QuestPDF.Infrastructure.IContainer container, Refaccionaria refaccionaria)
        {
            container.PaddingVertical(20).Column(col =>
            {
                col.Spacing(10);
                col.Item().Text(text => { text.Span("Nombre: ").SemiBold(); text.Span(refaccionaria.Nombre); });
                col.Item().Text(text => { text.Span("Dirección: ").SemiBold(); text.Span(refaccionaria.Direccion); });
                col.Item().Text(text => { text.Span("Teléfono: ").SemiBold(); text.Span(refaccionaria.Telefono); });
            });
        }

        private void ContenidoServicio(QuestPDF.Infrastructure.IContainer container, Servicio servicio)
        {
            container.PaddingVertical(20).Column(col =>
            {
                col.Spacing(20);
                col.Item().Text("Información General").Bold().FontSize(16);
                col.Item().Grid(grid => { grid.Columns(2); grid.Item().Text($"Cliente: {servicio.Cliente?.Nombre ?? "N/A"}"); grid.Item().Text($"Carro: {servicio.Carro?.Modelo ?? "N/A"} ({servicio.Carro?.Año})"); grid.Item().Text($"Tipo: {servicio.Tipo}"); grid.Item().Text($"Estatus: {servicio.Estatus}"); });
                if (servicio.ServicioProductos?.Any() == true)
                {
                    col.Item().Text("Productos Utilizados").Bold().FontSize(16);
                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns => { columns.RelativeColumn(3); columns.RelativeColumn(); columns.RelativeColumn(); columns.RelativeColumn(); });
                        table.Header(header => { header.Cell().Text("Producto"); header.Cell().Text("Cantidad"); header.Cell().Text("Precio Unit."); header.Cell().Text("Subtotal"); });
                        foreach (var sp in servicio.ServicioProductos) { table.Cell().Text(sp.Producto?.Nombre ?? "N/A"); table.Cell().Text(sp.Cantidad); table.Cell().Text($"${sp.Producto?.Precio:N2}"); table.Cell().Text($"${(sp.Cantidad * sp.Producto?.Precio):N2}"); }
                    });
                }
                col.Item().AlignRight().Text(text =>
                {
                    text.Span($"Precio Total: ${servicio.PrecioTotal:N2}").Bold();
                });
            });
        }
    }
}
