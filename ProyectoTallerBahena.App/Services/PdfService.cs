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

                    page.Background().Element(c =>
                    {
                        c.Row(row =>
                        {
                            row.RelativeItem(); // espacio vacío a la izquierda
                            row.ConstantItem(110).Element(container =>
                            {
                                container.PaddingTop(40)   // Para poder bajar el logo
                                         .PaddingRight(50) // corre un poco hacia la izquierda
                                         .Image(Path.Combine(AppContext.BaseDirectory, "wwwroot/images/Logo.png"));
                            });
                        });
                    });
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

                    col.Item().Text(titulo).SemiBold().FontSize(24).FontColor(QuestPDF.Helpers.Colors.Red.Medium);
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
                col.Item().Text("Información del Cliente").Bold().FontSize(16);

                col.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(1); 
                        columns.RelativeColumn(2); 
                    });

                    void AddRow(string label, string value)
                    {
                        table.Cell().Text(label).SemiBold();
                        table.Cell().Text(value ?? "N/A");
                    }

                    AddRow("Nombre", cliente.Nombre);
                    AddRow("Teléfono", cliente.Telefono);
                    AddRow("Email", cliente.Email);
                    AddRow("RFC", cliente.RFC);
                    AddRow("Fecha de Nacimiento", cliente.FechaNacimiento.ToString());
                });

                if (cliente.Carros != null && cliente.Carros.Any())
                {
                    col.Item().Text("Carros del cliente").SemiBold().FontSize(16);

                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                        });

                       
                        table.Header(header =>
                        {
                            header.Cell().Background("#FF4D4D").Padding(5).AlignCenter().Text("Modelo").SemiBold().FontColor("#FFFFFF");
                            header.Cell().Background("#FF4D4D").Padding(5).AlignCenter().Text("Marca").SemiBold().FontColor("#FFFFFF");
                            header.Cell().Background("#FF4D4D").Padding(5).AlignCenter().Text("Año").SemiBold().FontColor("#FFFFFF");
                        });

                        foreach (var auto in cliente.Carros)
                        {
                            table.Cell().BorderBottom(0.25f).BorderColor("#CDCDCD").Padding(5).AlignCenter().Text(auto.Modelo);
                            table.Cell().BorderBottom(0.25f).BorderColor("#CDCDCD").Padding(5).AlignCenter().Text(auto.Marca);
                            table.Cell().BorderBottom(0.25f).BorderColor("#CDCDCD").Padding(5).AlignCenter().Text(auto.Año.ToString());
                        }
                    });
                }
                else
                {
                    col.Item().Text("No tiene carros registrados.");
                }

                col.Item().Text("Servicios realizados").Bold().FontSize(16);

                if (cliente.Servicios != null && cliente.Servicios.Any())
                {
                    foreach (var servicio in cliente.Servicios)
                    {
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1); // Etiqueta
                                columns.RelativeColumn(3); // Valor
                            });

                            // Encabezado del servicio
                            table.Cell().ColumnSpan(2)
                                .Background("#FF4D4D") 
                                .Padding(5)
                                .AlignCenter()
                                .Text($"{servicio.Nombre}") 
                                .SemiBold()
                                .FontSize(12)
                                .FontColor("#FFFFFF");

                            // Función para agregar fila con línea horizontal y valor centrado
                            void AddRow(string label, string value)
                            {
                                table.Cell() // Columna etiqueta
                                    .BorderBottom(0.25f)
                                    .BorderColor("#CDCDCD")
                                    .Padding(5)
                                    .Text(label)
                                    .SemiBold();

                                table.Cell() // Columna valor
                                    .BorderBottom(0.25f)
                                    .BorderColor("#CDCDCD")
                                    .Padding(5)
                                    .AlignLeft() // centra el valor
                                    .Text(value ?? "");
                            }

                            AddRow("Nombre", servicio.Nombre);
                            AddRow("Descripción", servicio.Descripcion);
                            AddRow("Tipo de servicio", servicio.Tipo.ToString());
                            AddRow("Fecha (Inicio)", servicio.FechaInicio.ToString("dd/MM/yyyy"));
                            AddRow("Fecha (Conclusión)", servicio.FechaConclusion.ToString("dd/MM/yyyy"));
                            AddRow("Próximo servicio", servicio.ProximoServicio?.ToString("dd/MM/yyyy") ?? "");
                            AddRow("Fecha (Entrega)", servicio.FechaEntrega.ToString("dd/MM/yyyy"));
                            AddRow("Precio del servicio", servicio.PrecioServicio.ToString());
                            AddRow("Precio Total", servicio.PrecioTotal.ToString());
                            AddRow("Adeudo", servicio.Adeudo.ToString());
                        });

                        // Espacio entre servicios
                        col.Item().Text("");
                    }
                }
                else
                {
                    col.Item().Text("No tiene servicios registrados.");
                }
                if (cliente.Pagos != null && cliente.Pagos.Any())
                {
                    col.Item().Text("Pagos del cliente").SemiBold().FontSize(16);

                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                        });

                        table.Header(header =>
                        {
                            header.Cell().Background("#FF4D4D").Padding(5).AlignCenter().Text("Monto").SemiBold().FontColor("#FFFFFF");
                            header.Cell().Background("#FF4D4D").Padding(5).AlignCenter().Text("Cantidad por pago").SemiBold().FontColor("#FFFFFF");
                            header.Cell().Background("#FF4D4D").Padding(5).AlignCenter().Text("Fecha de pago").SemiBold().FontColor("#FFFFFF");
                            header.Cell().Background("#FF4D4D").Padding(5).AlignCenter().Text("Num# Servicio").SemiBold().FontColor("#FFFFFF");
                            header.Cell().Background("#FF4D4D").Padding(5).AlignCenter().Text("Servicio").SemiBold().FontColor("#FFFFFF");
                        });

                        foreach (var pago in cliente.Pagos)
                        {
                            table.Cell().BorderBottom(0.25f).BorderColor("CDCDCD").Padding(5).AlignCenter().Text(pago.Monto.ToString());
                            table.Cell().BorderBottom(0.25f).BorderColor("CDCDCD").Padding(5).AlignCenter().Text(pago.Anticipo.ToString());
                            table.Cell().BorderBottom(0.25f).BorderColor("CDCDCD").Padding(5).AlignCenter().Text(pago.FechaPago.ToString("dd/MM/yyyy"));
                            table.Cell().BorderBottom(0.25f).BorderColor("CDCDCD").Padding(5).AlignCenter().Text(pago.Servicio?.Id);
                            table.Cell().BorderBottom(0.25f).BorderColor("CDCDCD").Padding(5).AlignCenter().Text(pago.Servicio?.Nombre ?? "SN/S");

                        }
                    });
                }
                else
                {
                    col.Item().Text("No tiene pagos registrados.");
                }

            });
        }

        private void ContenidoCarro(QuestPDF.Infrastructure.IContainer container, Carro carro)
        {
            container.PaddingVertical(20).Column(col =>
            {
                col.Spacing(10);
                col.Item().Text("Información del Carro").Bold().FontSize(16);


                col.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(2);
                    });

                    void AddRow(string label, string value)
                    {
                        table.Cell().Text(label).SemiBold();
                        table.Cell().Text(value ?? "N/A");
                    }

                    AddRow("Modelo", carro.Modelo);
                    AddRow("Marca", carro.Marca);
                    AddRow("Año", carro.Año.ToString());
                    AddRow("Propietario", carro.Cliente?.Nombre ?? "N/A");
                });
                col.Item().Text("Servicios realizados").Bold().FontSize(16);

                if (carro.Servicios != null && carro.Servicios.Any())
                {
                    foreach (var servicio in carro.Servicios)
                    {
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1); // Etiqueta
                                columns.RelativeColumn(3); // Valor
                            });

                            // Encabezado del servicio
                            table.Cell().ColumnSpan(2)
                                .Background("#FF4D4D") 
                                .Padding(5)
                                .AlignCenter()
                                .Text($"{servicio.Nombre}") 
                                .SemiBold()
                                .FontSize(12)
                                .FontColor("#FFFFFF"); 

                            // Función para agregar fila con línea horizontal y valor centrado
                            void AddRow(string label, string value)
                            {
                                table.Cell() // Columna etiqueta
                                    .BorderBottom(0.25f)
                                    .BorderColor("#CDCDCD")
                                    .Padding(5)
                                    .Text(label)
                                    .SemiBold();

                                table.Cell() // Columna valor
                                    .BorderBottom(0.25f)
                                    .BorderColor("#CDCDCD")
                                    .Padding(5)
                                    .AlignLeft() // centra el valor
                                    .Text(value ?? "");
                            }

                            AddRow("Nombre", servicio.Nombre);
                            AddRow("Descripción", servicio.Descripcion);
                            AddRow("Tipo de servicio", servicio.Tipo.ToString());
                            AddRow("Fecha (Inicio)", servicio.FechaInicio.ToString("dd/MM/yyyy"));
                            AddRow("Fecha (Conclusión)", servicio.FechaConclusion.ToString("dd/MM/yyyy"));
                            AddRow("Próximo servicio", servicio.ProximoServicio?.ToString("dd/MM/yyyy") ?? "");
                            AddRow("Fecha (Entrega)", servicio.FechaEntrega.ToString("dd/MM/yyyy"));
                            AddRow("Precio del servicio", servicio.PrecioServicio.ToString());
                            AddRow("Precio Total", servicio.PrecioTotal.ToString());
                            AddRow("Adeudo", servicio.Adeudo.ToString());
                        });

                        // Espacio entre servicios
                        col.Item().Text("");
                    }
                }
                else
                {
                    col.Item().Text("No tiene servicios registrados.");
                }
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
                col.Spacing(10);
                col.Item().Text("Información General").Bold().FontSize(16);
                col.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(1); // Columna de etiqueta
                        columns.RelativeColumn(2); // Columna de valor
                    });

                    void AddRow(string label, string value)
                    {
                        table.Cell().Text(label).SemiBold();
                        table.Cell().Text(value ?? "N/A");
                    }

                    AddRow("Cliente", servicio.Cliente?.Nombre);
                    AddRow("Nombre (Servicio)", servicio.Nombre);
                    AddRow("Carro", $"{servicio.Carro?.Modelo ?? "N/A"} - Año ({servicio.Carro?.Año})");
                    AddRow("Descripción", servicio.Descripcion);
                    AddRow("Tipo", servicio.Tipo.ToString());
                    AddRow("Estatus", servicio.Estatus.ToString());
                    AddRow("Fecha agendada", servicio.FechaAgendada.ToString("dd/MM/yyyy"));
                    AddRow("Fecha inicio", servicio.FechaInicio.ToString("dd/MM/yyyy"));
                    AddRow("Fecha conclusión", servicio.FechaConclusion.ToString("dd/MM/yyyy"));
                    AddRow("Fecha entrega", servicio.FechaEntrega.ToString("dd/MM/yyyy"));
                    AddRow("Próximo servicio", servicio.ProximoServicio?.ToString("dd/MM/yyyy"));
                    AddRow("Precio (Mano de obra)", servicio.PrecioServicio.ToString("C"));
                    AddRow("Adeudo", servicio.Adeudo.ToString());
                });

                if (servicio.ServicioProductos?.Any() == true)
                {
                    col.Item().Text("Productos Utilizados").Bold().FontSize(16);

                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(3);
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                        });

                        
                        table.Header(header =>
                        {
                            header.Cell().Background("#FF4D4D").Padding(5).AlignCenter().Text("Producto").SemiBold().FontColor("#FFFFFF");
                            header.Cell().Background("#FF4D4D").Padding(5).AlignCenter().Text("Cantidad").SemiBold().FontColor("#FFFFFF");
                            header.Cell().Background("#FF4D4D").Padding(5).AlignCenter().Text("Precio Unit.").SemiBold().FontColor("#FFFFFF");
                            header.Cell().Background("#FF4D4D").Padding(5).AlignCenter().Text("Subtotal").SemiBold().FontColor("#FFFFFF");
                        });

                        // Filas de productos con línea horizontal tenue
                        foreach (var sp in servicio.ServicioProductos)
                        {
                            table.Cell().BorderBottom(0.25f).BorderColor("#CDCDCD").Padding(5).AlignCenter().Text(sp.Producto?.Nombre ?? "N/A");
                            table.Cell().BorderBottom(0.25f).BorderColor("#CDCDCD").Padding(5).AlignCenter().Text(sp.Cantidad.ToString());
                            table.Cell().BorderBottom(0.25f).BorderColor("#CDCDCD").Padding(5).AlignCenter().Text($"${sp.Producto?.Precio:N2}");
                            table.Cell().BorderBottom(0.25f).BorderColor("#CDCDCD").Padding(5).AlignCenter().Text($"${(sp.Cantidad * (sp.Producto?.Precio ?? 0)):N2}");
                        }
                    });
                }
                else
                {
                    col.Item().Text("No tiene productos registrados.");
                }

                // Precio total alineado a la derecha
                col.Item().AlignRight().Text(text =>
                {
                    text.Span($"Precio Total: ${servicio.PrecioTotal:N2}").Bold();
                });

                if (servicio.Pagos != null && servicio.Pagos.Any())
                {
                    col.Item().Text("Pagos del servicio").SemiBold().FontSize(16);

                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                        });

                     
                        table.Header(header =>
                        {
                            header.Cell().Background("#FF4D4D").Padding(5).AlignCenter().Text("Monto").SemiBold().FontColor("#FFFFFF");
                            header.Cell().Background("#FF4D4D").Padding(5).AlignCenter().Text("Cantidad por pago").SemiBold().FontColor("#FFFFFF");
                            header.Cell().Background("#FF4D4D").Padding(5).AlignCenter().Text("Fecha de pago").SemiBold().FontColor("#FFFFFF");
                        });

                        // Filas de pagos con línea horizontal tenue
                        foreach (var pago in servicio.Pagos)
                        {
                            table.Cell().BorderBottom(0.25f).BorderColor("#CDCDCD").Padding(5).AlignCenter().Text(pago.Monto.ToString());
                            table.Cell().BorderBottom(0.25f).BorderColor("#CDCDCD").Padding(5).AlignCenter().Text(pago.Anticipo.ToString());
                            table.Cell().BorderBottom(0.25f).BorderColor("#CDCDCD").Padding(5).AlignCenter().Text(pago.FechaPago.ToString("dd/MM/yyyy"));
                        }
                    });
                }
                else
                {
                    col.Item().Text("No tiene pagos registrados.");
                }

            });
        }
    }
}
