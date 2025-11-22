    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using Syncfusion.Pdf;
    using Syncfusion.Pdf.Graphics;
    using Syncfusion.Drawing;
    using System.Globalization;

namespace ProyectoTallerBahena.App.Services
{
        public class PdfService
        {
            // --- MÉTODOS PÚBLICOS PARA GENERAR CADA PDF (manteniendo tus firmas) ---
            // Devuelven byte[] igual que antes (puedes guardarlo o abrirlo en el dispositivo)
            public byte[] GenerarPdfCliente(ProyectoTallerBahena.Shared.Domain.Cliente cliente) =>
                GenerarDocumento(bytes =>
                {
                    using var doc = new PdfDocument();
                    var page = doc.Pages.Add();
                    var g = page.Graphics;
                    float y = 20;

                    DibujarEncabezado(g, ref y, "Detalles del Cliente");

                    DibujarContenidoCliente(g, ref y, cliente);

                    DibujarPieDePagina(doc);

                    doc.Save(bytes);
                }, $"Cliente_{SanitizeFileName(cliente?.Nombre)}");

            public byte[] GenerarPdfCarro(ProyectoTallerBahena.Shared.Domain.Carro carro) =>
                GenerarDocumento(bytes =>
                {
                    using var doc = new PdfDocument();
                    var page = doc.Pages.Add();
                    var g = page.Graphics;
                    float y = 20;

                    DibujarEncabezado(g, ref y, "Detalles del Carro");

                    DibujarContenidoCarro(g, ref y, carro);

                    DibujarPieDePagina(doc);

                    doc.Save(bytes);
                }, $"Carro_{SanitizeFileName(carro?.Modelo)}");

            public byte[] GenerarPdfEmpleado(ProyectoTallerBahena.Shared.Domain.Empleado empleado) =>
                GenerarDocumento(bytes =>
                {
                    using var doc = new PdfDocument();
                    var page = doc.Pages.Add();
                    var g = page.Graphics;
                    float y = 20;

                    DibujarEncabezado(g, ref y, "Detalles del Empleado");

                    DibujarContenidoEmpleado(g, ref y, empleado);

                    DibujarPieDePagina(doc);

                    doc.Save(bytes);
                }, $"Empleado_{SanitizeFileName(empleado?.Nombre)}");

            public byte[] GenerarPdfServicio(ProyectoTallerBahena.Shared.Domain.Servicio servicio) =>
                GenerarDocumento(bytes =>
                {
                    using var doc = new PdfDocument();
                    var page = doc.Pages.Add();
                    var g = page.Graphics;
                    float y = 20;

                    DibujarEncabezado(g, ref y, "Detalles del Servicio");

                    DibujarContenidoServicio(g, ref y, servicio);

                    DibujarPieDePagina(doc);

                    doc.Save(bytes);
                }, $"Servicio_{servicio?.Id}");

            public byte[] GenerarPdfMarca(ProyectoTallerBahena.Shared.Domain.Marca marca) =>
                GenerarDocumento(bytes =>
                {
                    using var doc = new PdfDocument();
                    var page = doc.Pages.Add();
                    var g = page.Graphics;
                    float y = 20;

                    DibujarEncabezado(g, ref y, "Detalles de la Marca");

                    DibujarContenidoMarca(g, ref y, marca);

                    DibujarPieDePagina(doc);

                    doc.Save(bytes);
                }, $"Marca_{SanitizeFileName(marca?.Nombre)}");

            public byte[] GenerarPdfPago(ProyectoTallerBahena.Shared.Domain.Pago pago) =>
                GenerarDocumento(bytes =>
                {
                    using var doc = new PdfDocument();
                    var page = doc.Pages.Add();
                    var g = page.Graphics;
                    float y = 20;

                    DibujarEncabezado(g, ref y, "Detalles del Pago");

                    DibujarContenidoPago(g, ref y, pago);

                    DibujarPieDePagina(doc);

                    doc.Save(bytes);
                }, $"Pago_{DateTime.Now:yyyyMMddHHmmss}");

            public byte[] GenerarPdfProducto(ProyectoTallerBahena.Shared.Domain.Producto producto) =>
                GenerarDocumento(bytes =>
                {
                    using var doc = new PdfDocument();
                    var page = doc.Pages.Add();
                    var g = page.Graphics;
                    float y = 20;

                    DibujarEncabezado(g, ref y, "Detalles del Producto");

                    DibujarContenidoProducto(g, ref y, producto);

                    DibujarPieDePagina(doc);

                    doc.Save(bytes);
                }, $"Producto_{SanitizeFileName(producto?.Nombre)}");

            public byte[] GenerarPdfRefaccionaria(ProyectoTallerBahena.Shared.Domain.Refaccionaria refaccionaria) =>
                GenerarDocumento(bytes =>
                {
                    using var doc = new PdfDocument();
                    var page = doc.Pages.Add();
                    var g = page.Graphics;
                    float y = 20;

                    DibujarEncabezado(g, ref y, "Detalles de la Refaccionaria");

                    DibujarContenidoRefaccionaria(g, ref y, refaccionaria);

                    DibujarPieDePagina(doc);

                    doc.Save(bytes);
                }, $"Refaccionaria_{SanitizeFileName(refaccionaria?.Nombre)}");

            // ============================
            //   GENERADOR COMÚN (helper)
            // ============================
            // Ejecuta la acción que construye el PDF y devuelve byte[]; además guarda un archivo físico en AppDataDirectory
            private byte[] GenerarDocumento(Action<MemoryStream> buildAction, string fileNamePrefix)
            {
                // memoria
                using var ms = new MemoryStream();
                buildAction(ms);

                var pdfBytes = ms.ToArray();

                try
                {
                    // Guardar también en almacenamiento interno para que el teléfono pueda abrirlo
                    var folder = FileSystem.AppDataDirectory; // ruta segura en Android
                    Directory.CreateDirectory(folder);
                    var filePath = Path.Combine(folder, $"{fileNamePrefix}.pdf");
                    File.WriteAllBytes(filePath, pdfBytes);
                }
                catch
                {
                    // si falla guardar en disco no rompo la generación: devuelvo byte[]
                }

                return pdfBytes;
            }

            // ============================
            //      ENCABEZADO (logo + título)
            // ============================
            private void DibujarEncabezado(PdfGraphics g, ref float y, string titulo)
            {
                var titleFont = new PdfStandardFont(PdfFontFamily.Helvetica, 20, PdfFontStyle.Bold);
                var normalFont = new PdfStandardFont(PdfFontFamily.Helvetica, 10);

                // Intentar cargar logo desde la misma ruta que tenías en QuestPDF
                try
                {
                    var logoPath = Path.Combine(AppContext.BaseDirectory, "wwwroot", "images", "Logo.png");
                    if (File.Exists(logoPath))
                    {
                        using var logoStream = File.OpenRead(logoPath);
                        var bitmap = new PdfBitmap(logoStream);
                        // dibuja el logo a la derecha
                        g.DrawImage(bitmap, new RectangleF(420, y, 120, 60));
                    }
                }
                catch
                {
                    // si algo falla con el logo, lo ignoramos (no rompe la generación)
                }

                g.DrawString(titulo, titleFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y));
                y += 30;

                // fecha
                g.DrawString($"Fecha de Emisión: {DateTime.Now:dd/MM/yyyy HH:mm}", normalFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y));
                y += 18;

                // línea separadora
                g.DrawLine(new PdfPen(PdfBrushes.Black, 1), new Syncfusion.Drawing.PointF(20, y), new Syncfusion.Drawing.PointF(560, y));
                y += 18;
            }

            // ============================
            //      PIE DE PÁGINA (numeración)
            // ============================
            private void DibujarPieDePagina(PdfDocument document)
            {
                var footerFont = new PdfStandardFont(PdfFontFamily.Helvetica, 10);
                for (int i = 0; i < document.Pages.Count; i++)
                {
                    var page = document.Pages[i];
                    var g = page.Graphics;

                    string text = $"Página {i + 1} de {document.Pages.Count}";
                    var size = footerFont.MeasureString(text);
                    float x = (page.GetClientSize().Width - size.Width) / 2;
                    float y = page.GetClientSize().Height - 30;
                    g.DrawString(text, footerFont, PdfBrushes.Gray, new Syncfusion.Drawing.PointF(x, y));
                }
            }

            // ============================
            //  CONTENIDOS (convertidos de tus métodos QuestPDF)
            //  Mantienen las mismas propiedades que usabas
            // ============================

            private void DibujarContenidoCliente(PdfGraphics g, ref float y, ProyectoTallerBahena.Shared.Domain.Cliente cliente)
            {
                var headerFont = new PdfStandardFont(PdfFontFamily.Helvetica, 16, PdfFontStyle.Bold);
                var labelFont = new PdfStandardFont(PdfFontFamily.Helvetica, 12, PdfFontStyle.Bold);
                var valueFont = new PdfStandardFont(PdfFontFamily.Helvetica, 12);

            g.DrawString("Información del Cliente", headerFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y));
            y += 22;

            // Tabla simple: etiqueta - valor (dos columnas)
            void Row(string label, string value, ref float yPos)
            {
                g.DrawString(label, labelFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, yPos));
                g.DrawString(value ?? "N/A", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(160, yPos));
                yPos += 18;
            }

            Row("Nombre", cliente?.Nombre, ref y);
            Row("Teléfono", cliente?.Telefono, ref y);
            Row("Email", cliente?.Email, ref y);
            Row("RFC", cliente?.RFC, ref y);
            Row("Fecha de Nacimiento", cliente?.FechaNacimiento.ToString(), ref y);

            y += 8;
            // Carros del cliente (si existen) — mantengo exactamente Modelo, Marca, Año como en tu código
            if (cliente?.Carros != null && cliente.Carros.Any())
                {
                    g.DrawString("Carros del cliente", headerFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y));
                    y += 20;

                    // encabezados
                    g.DrawString("Modelo", labelFont, PdfBrushes.White, new Syncfusion.Drawing.PointF(20, y));
                    g.DrawString("Marca", labelFont, PdfBrushes.White, new Syncfusion.Drawing.PointF(250, y));
                    g.DrawString("Año", labelFont, PdfBrushes.White, new Syncfusion.Drawing.PointF(420, y));

                    // fondo rojo para encabezado
                    g.DrawRectangle(new PdfPen(PdfBrushes.Transparent), new RectangleF(18, y - 2, 520, 18));
                    // (dibujar fila por fila)
                    y += 20;

                    foreach (var auto in cliente.Carros)
                    {
                        g.DrawString(auto.Modelo ?? "", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y));
                        g.DrawString(auto.Marca ?? "", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(250, y));
                        g.DrawString(auto.Año.ToString(), valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(420, y));
                        y += 18;
                    }
                }
                else
                {
                    g.DrawString("No tiene carros registrados.", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y));
                    y += 18;
                }

                y += 8;

                // Servicios realizados — mantengo tu estructura exacta
                g.DrawString("Servicios realizados", headerFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y));
                y += 20;

            if (cliente?.Servicios != null && cliente.Servicios.Any())
            {
                foreach (var servicio in cliente.Servicios)
                {
                    // Título del servicio
                    g.DrawString(servicio.Nombre ?? "", labelFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y));
                    y += 18;

                    void ServiceRow(string label, string value, ref float yPos)
                    {
                        g.DrawString(label, labelFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, yPos));
                        g.DrawString(value ?? "", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(200, yPos));
                        yPos += 16;
                    }

                    // Llamadas corregidas
                    ServiceRow("Nombre", servicio.Nombre, ref y);
                    ServiceRow("Descripción", servicio.Descripcion, ref y);
                    ServiceRow("Tipo de servicio", servicio.Tipo.ToString(), ref y);
                    ServiceRow("Fecha (Inicio)", servicio.FechaInicio.ToString("dd/MM/yyyy"), ref y);
                    ServiceRow("Fecha (Conclusión)", servicio.FechaConclusion.ToString("dd/MM/yyyy"), ref y);
                    ServiceRow("Próximo servicio", servicio.ProximoServicio?.ToString("dd/MM/yyyy") ?? "", ref y);
                    ServiceRow("Fecha (Entrega)", servicio.FechaEntrega.ToString("dd/MM/yyyy"), ref y);
                    ServiceRow("Precio del servicio", servicio.PrecioServicio.ToString(CultureInfo.CurrentCulture), ref y);
                    ServiceRow("Precio Total", servicio.PrecioTotal.ToString(CultureInfo.CurrentCulture), ref y);
                    ServiceRow("Adeudo", servicio.Adeudo.ToString(), ref y);

                    y += 6; // espacio entre servicios
                }
            }
            else
            {
                g.DrawString("No tiene servicios registrados.", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y));
                y += 18;
            }

            y += 6;

            // Pagos del cliente (mantengo tus columnas)
            if (cliente?.Pagos != null && cliente.Pagos.Any())
                {
                    g.DrawString("Pagos del cliente", headerFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y));
                    y += 20;

                    // encabezados básicos
                    g.DrawString("Monto", labelFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y));
                    g.DrawString("Cantidad por pago", labelFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(150, y));
                    g.DrawString("Fecha de pago", labelFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(320, y));
                    g.DrawString("Num# Servicio", labelFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(420, y));
                    g.DrawString("Servicio", labelFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(480, y));
                    y += 18;

                    foreach (var pago in cliente.Pagos)
                    {
                        g.DrawString(pago.Monto.ToString(), valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y));
                        g.DrawString(pago.Anticipo.ToString(), valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(150, y));
                        g.DrawString(pago.FechaPago.ToString("dd/MM/yyyy"), valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(320, y));
                        g.DrawString(pago.Servicio?.Id.ToString() ?? "", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(420, y));
                        g.DrawString(pago.Servicio?.Nombre ?? "SN/S", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(480, y));
                        y += 16;
                    }
                }
                else
                {
                    // no mostrar nada si no hay pagos (igual que antes)
                }
            }

            private void DibujarContenidoCarro(PdfGraphics g, ref float y, ProyectoTallerBahena.Shared.Domain.Carro carro)
            {
                var headerFont = new PdfStandardFont(PdfFontFamily.Helvetica, 16, PdfFontStyle.Bold);
                var labelFont = new PdfStandardFont(PdfFontFamily.Helvetica, 12, PdfFontStyle.Bold);
                var valueFont = new PdfStandardFont(PdfFontFamily.Helvetica, 12);

                g.DrawString("Información del Carro", headerFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y));
                y += 22;

            void Row(string label, string value, ref float yPos)
            {
                g.DrawString(label, labelFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, yPos));
                g.DrawString(value ?? "N/A", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(200, yPos));
                yPos += 18;
            }

            Row("Modelo", carro?.Modelo, ref y);
            Row("Marca", carro?.Marca, ref y);
            Row("Año", carro?.Año?.ToString(), ref y);
            Row("Propietario", carro?.Cliente?.Nombre ?? "N/A", ref y);

            y += 6;

            g.DrawString("Servicios realizados", headerFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y));
            y += 18;

            if (carro?.Servicios != null && carro.Servicios.Any())
            {
                foreach (var servicio in carro.Servicios)
                {
                    g.DrawString(servicio.Nombre ?? "", labelFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y));
                    y += 16;

                    void ServiceRow(string label, string value, ref float yPos)
                    {
                        g.DrawString(label, labelFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, yPos));
                        g.DrawString(value ?? "", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(200, yPos));
                        yPos += 14;
                    }

                    ServiceRow("Nombre", servicio.Nombre, ref y);
                    ServiceRow("Descripción", servicio.Descripcion, ref y);
                    ServiceRow("Tipo de servicio", servicio.Tipo.ToString(), ref y);
                    ServiceRow("Fecha (Inicio)", servicio.FechaInicio.ToString("dd/MM/yyyy"), ref y);
                    ServiceRow("Fecha (Conclusión)", servicio.FechaConclusion.ToString("dd/MM/yyyy"), ref y);
                    ServiceRow("Próximo servicio", servicio.ProximoServicio?.ToString("dd/MM/yyyy") ?? "", ref y);
                    ServiceRow("Fecha (Entrega)", servicio.FechaEntrega.ToString("dd/MM/yyyy"), ref y);
                    ServiceRow("Precio del servicio", servicio.PrecioServicio.ToString(CultureInfo.CurrentCulture), ref y);
                    ServiceRow("Precio Total", servicio.PrecioTotal.ToString(CultureInfo.CurrentCulture), ref y);
                    ServiceRow("Adeudo", servicio.Adeudo.ToString(), ref y);

                    y += 6;
                }
            }
            else
            {
                g.DrawString("No tiene servicios registrados.", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y));
                y += 16;
            }
        }

        private void DibujarContenidoEmpleado(PdfGraphics g, ref float y, ProyectoTallerBahena.Shared.Domain.Empleado empleado)
            {
                var labelFont = new PdfStandardFont(PdfFontFamily.Helvetica, 12, PdfFontStyle.Bold);
                var valueFont = new PdfStandardFont(PdfFontFamily.Helvetica, 12);

                g.DrawString("Empleado", labelFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y));
                y += 18;

                g.DrawString($"Nombre: {empleado?.Nombre}", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y)); y += 16;
                g.DrawString($"Fecha de Nacimiento: {empleado?.FechaNacimiento:dd/MM/yyyy}", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y)); y += 16;
                g.DrawString($"Género: {empleado?.Sexo}", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y)); y += 16;
            }

            private void DibujarContenidoMarca(PdfGraphics g, ref float y, ProyectoTallerBahena.Shared.Domain.Marca marca)
            {
                var labelFont = new PdfStandardFont(PdfFontFamily.Helvetica, 12, PdfFontStyle.Bold);
                var valueFont = new PdfStandardFont(PdfFontFamily.Helvetica, 12);

                g.DrawString("Marca", labelFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y));
                y += 16;

                g.DrawString($"Nombre: {marca?.Nombre}", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y)); y += 16;
            }

            private void DibujarContenidoPago(PdfGraphics g, ref float y, ProyectoTallerBahena.Shared.Domain.Pago pago)
            {
                var labelFont = new PdfStandardFont(PdfFontFamily.Helvetica, 12, PdfFontStyle.Bold);
                var valueFont = new PdfStandardFont(PdfFontFamily.Helvetica, 12);

                g.DrawString("Pago", labelFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y));
                y += 16;

                g.DrawString($"Monto: {pago?.Monto.ToString("C")}", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y)); y += 14;
                g.DrawString($"Anticipo: {pago?.Anticipo.ToString()}", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y)); y += 14;
                g.DrawString($"Fecha de Pago: {pago?.FechaPago:dd/MM/yyyy}", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y)); y += 14;
                g.DrawString($"Cliente: {pago?.Cliente?.Nombre ?? "N/A"}", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y)); y += 14;
                g.DrawString($"Servicio: {pago?.Servicio?.Nombre ?? "N/A"}", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y)); y += 14;
            }

            private void DibujarContenidoProducto(PdfGraphics g, ref float y, ProyectoTallerBahena.Shared.Domain.Producto producto)
            {
                var labelFont = new PdfStandardFont(PdfFontFamily.Helvetica, 12, PdfFontStyle.Bold);
                var valueFont = new PdfStandardFont(PdfFontFamily.Helvetica, 12);

                g.DrawString("Producto", labelFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y));
                y += 16;

                g.DrawString($"Nombre: {producto?.Nombre}", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y)); y += 14;
                g.DrawString($"Categoría: {producto?.Categoria}", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y)); y += 14;
                g.DrawString($"Precio: {producto?.Precio.ToString("C")}", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y)); y += 14;
                g.DrawString($"Marca: {producto?.Marca?.Nombre ?? "N/A"}", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y)); y += 14;
                g.DrawString($"Refaccionaria: {producto?.Refaccionaria?.Nombre ?? "N/A"}", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y)); y += 14;
            }

            private void DibujarContenidoRefaccionaria(PdfGraphics g, ref float y, ProyectoTallerBahena.Shared.Domain.Refaccionaria refaccionaria)
            {
                var labelFont = new PdfStandardFont(PdfFontFamily.Helvetica, 12, PdfFontStyle.Bold);
                var valueFont = new PdfStandardFont(PdfFontFamily.Helvetica, 12);

                g.DrawString("Refaccionaria", labelFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y));
                y += 16;

                g.DrawString($"Nombre: {refaccionaria?.Nombre}", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y)); y += 14;
                g.DrawString($"Dirección: {refaccionaria?.Direccion}", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y)); y += 14;
                g.DrawString($"Teléfono: {refaccionaria?.Telefono}", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y)); y += 14;
            }

            private void DibujarContenidoServicio(PdfGraphics g, ref float y, ProyectoTallerBahena.Shared.Domain.Servicio servicio)
            {
                var headerFont = new PdfStandardFont(PdfFontFamily.Helvetica, 16, PdfFontStyle.Bold);
                var labelFont = new PdfStandardFont(PdfFontFamily.Helvetica, 12, PdfFontStyle.Bold);
                var valueFont = new PdfStandardFont(PdfFontFamily.Helvetica, 12);
            g.DrawString("Información General", headerFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y));
            y += 22;

            void Row(string label, string value, ref float yPos)
            {
                g.DrawString(label, labelFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, yPos));
                g.DrawString(value ?? "N/A", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(220, yPos));
                yPos += 18;
            }

            Row("Cliente", servicio?.Cliente?.Nombre, ref y);
            Row("Nombre (Servicio)", servicio?.Nombre, ref y);
            Row("Carro", $"{servicio?.Carro?.Modelo ?? "N/A"} - Año ({servicio?.Carro?.Año})", ref y);
            Row("Descripción", servicio?.Descripcion, ref y);
            Row("Tipo", servicio?.Tipo.ToString(), ref y);
            Row("Estatus", servicio?.Estatus.ToString(), ref y);
            Row("Fecha agendada", servicio?.FechaAgendada.ToString("dd/MM/yyyy"), ref y);
            Row("Fecha inicio", servicio?.FechaInicio.ToString("dd/MM/yyyy"), ref y);
            Row("Fecha conclusión", servicio?.FechaConclusion.ToString("dd/MM/yyyy"), ref y);
            Row("Fecha entrega", servicio?.FechaEntrega.ToString("dd/MM/yyyy"), ref y);
            Row("Próximo servicio", servicio?.ProximoServicio?.ToString("dd/MM/yyyy"), ref y);
            Row("Precio (Mano de obra)", servicio?.PrecioServicio.ToString("C"), ref y);
            Row("Adeudo", servicio?.Adeudo.ToString(), ref y);

            y += 6;
            // Productos utilizados (igual a tu código)
            if (servicio?.ServicioProductos?.Any() == true)
                {
                    g.DrawString("Productos Utilizados", headerFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y));
                    y += 20;

                    // encabezados
                    g.DrawString("Producto", labelFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y));
                    g.DrawString("Cantidad", labelFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(300, y));
                    g.DrawString("Precio Unit.", labelFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(360, y));
                    g.DrawString("Subtotal", labelFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(450, y));
                    y += 18;

                    foreach (var sp in servicio.ServicioProductos)
                    {
                        g.DrawString(sp.Producto?.Nombre ?? "N/A", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y));
                        g.DrawString(sp.Cantidad.ToString(), valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(300, y));
                        g.DrawString((sp.Producto?.Precio ?? 0).ToString("C"), valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(360, y));
                        g.DrawString((sp.Cantidad * (sp.Producto?.Precio ?? 0)).ToString("C"), valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(450, y));
                        y += 16;
                    }
                }
                else
                {
                    g.DrawString("No tiene productos registrados.", valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y));
                    y += 18;
                }

                y += 6;

                // Precio total alineado a la derecha
                var totalText = $"Precio Total: {servicio?.PrecioTotal.ToString("C")}";
                var totalFont = new PdfStandardFont(PdfFontFamily.Helvetica, 12, PdfFontStyle.Bold);
                var measure = totalFont.MeasureString(totalText);
                g.DrawString(totalText, totalFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(520 - measure.Width, y));
                y += 20;

                // Pagos del servicio (si hay)
                if (servicio?.Pagos != null && servicio.Pagos.Any())
                {
                    g.DrawString("Pagos del servicio", headerFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y));
                    y += 18;

                    // encabezados
                    g.DrawString("Monto", labelFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y));
                    g.DrawString("Cantidad por pago", labelFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(150, y));
                    g.DrawString("Fecha de pago", labelFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(360, y));
                    y += 16;

                    foreach (var pago in servicio.Pagos)
                    {
                        g.DrawString(pago.Monto.ToString(), valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(20, y));
                    g.DrawString(pago.Anticipo.ToString(), valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(150, y));
                        g.DrawString(pago.FechaPago.ToString("dd/MM/yyyy"), valueFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(360, y));
                        y += 14;
                    }
                }
            }

            // ============================
            //   UTILIDADES
            // ============================
            private static string SanitizeFileName(string name)
            {
                if (string.IsNullOrWhiteSpace(name)) return "doc";
                foreach (var c in Path.GetInvalidFileNameChars()) name = name.Replace(c, '-');
                return name.Replace(' ', '_');
            }
        }
}

