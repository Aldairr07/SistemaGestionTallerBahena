# Sistema de Gestión – Taller Mecánico Bahena

Aplicación de escritorio para administrar la operación diaria del **Taller Mecánico Bahena** (Iguala, Guerrero): clientes, vehículos, servicios, pagos, productos, marcas, refaccionarias y empleados.

Proyecto desarrollado durante la **estadía de TSU en Desarrollo de Software Multiplataforma** (mayo – agosto 2025) para un negocio real, con mejoras posteriores.

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet)
![MAUI Blazor](https://img.shields.io/badge/.NET%20MAUI-Blazor%20Hybrid-512BD4)
![SQLite](https://img.shields.io/badge/SQLite-EF%20Core-003B57?logo=sqlite)
![Plataforma](https://img.shields.io/badge/Plataforma-Windows-0078D6?logo=windows)

---

## Descripción

Antes del sistema, el taller llevaba el control de sus clientes y servicios de forma manual. Esta aplicación centraliza esa información para que el dueño pueda:

- Registrar clientes con sus vehículos y consultar todo su historial en un solo lugar.
- Dar seguimiento a cada servicio (preventivo, correctivo o reparación) desde que se agenda hasta que se entrega.
- Llevar el control de pagos, anticipos y adeudos por servicio.
- Mantener un catálogo de productos y refacciones organizado por categoría, marca y refaccionaria.
- Generar documentos PDF con el detalle de cualquier registro.

El sistema está pensado para un solo usuario (el dueño del taller), por lo que no maneja inicio de sesión ni roles.

## Funcionalidades

| Módulo | Qué permite hacer |
|---|---|
| **Clientes** | Alta, edición, búsqueda por nombre y vista de detalle con sus carros, servicios y pagos. |
| **Carros** | Registro de vehículos asociados a un cliente e historial de servicios realizados a cada uno. |
| **Servicios** | Registro de servicios por tipo (preventivo, correctivo, reparación) y estatus (en espera, en servicio, terminado); fechas de agenda, inicio, conclusión, entrega y próximo servicio; productos utilizados y cálculo del precio total y el adeudo. |
| **Pagos** | Registro de pagos y anticipos por servicio. |
| **Productos** | Catálogo de refacciones por categoría (motor, frenos, suspensión, transmisión, etc.), con marca, precio y refaccionaria. |
| **Marcas** | Catálogo de marcas de productos. |
| **Refaccionarias** | Proveedores de refacciones con dirección y teléfono. |
| **Empleados** | Registro y consulta de empleados del taller. |
| **Panel de control** | Acceso rápido a las consultas de todos los módulos. |
| **Reportes PDF** | Exportación del detalle de clientes, carros, servicios, pagos, productos, etc. |

Además incluye validaciones de datos en los formularios (campos obligatorios, rangos, formato de correo) y mensajes de confirmación con SweetAlert2.

## Tecnologías

- **C# / .NET 9**
- **.NET MAUI Blazor Hybrid**: interfaz con componentes Razor dentro de una aplicación nativa de escritorio
- **Entity Framework Core 9** con **SQLite** como base de datos local
- **QuestPDF**: generación de documentos PDF
- **SweetAlert2** (CurrieTechnologies.Razor.SweetAlert2): alertas y confirmaciones
- **QuickGrid**: tablas de datos
- **Azure DevOps**: control de versiones y trabajo en equipo durante el desarrollo

## Arquitectura

La solución está dividida en dos proyectos:

```
ProyectoTallerBahena.sln
├── ProyectoTallerBahena.Shared/     # Modelos de dominio, enums y validaciones personalizadas
│   ├── Domain/                      # Cliente, Carro, Servicio, Pago, Producto, Marca, Refaccionaria, Empleado...
│   ├── Enums/                       # Categoría, Estatus, Tipo de servicio, Género
│   └── Validators/
└── ProyectoTallerBahena.App/        # Aplicación .NET MAUI Blazor
    ├── Data/                        # TallerDbContext (EF Core + SQLite)
    ├── Contracts/                   # Interfaces de repositorios y servicios
    ├── Repositories/                # Acceso a datos
    ├── Services/                    # Lógica de negocio y generación de PDF
    └── Components/                  # Páginas Razor (agregar, buscar, detalle, actualizar)
```

Se aplicó el **patrón Repositorio** con una **capa de servicios** e **inyección de dependencias**, separando la interfaz, la lógica de negocio y el acceso a datos. El diagrama de clases del dominio está en [`DiagramaDeClases.md`](DiagramaDeClases.md).

## Cómo ejecutarlo

**Requisitos**
- Windows 10 (versión 1809 o superior) u 11
- Visual Studio 2022 o posterior con la carga de trabajo **Desarrollo de interfaces de usuario de aplicaciones multiplataforma de .NET (.NET MAUI)**
- SDK de .NET 9

**Pasos**
1. Clona el repositorio:
   ```bash
   git clone https://github.com/Aldairr07/SistemaGestionTallerBahena.git
   ```
2. Abre `ProyectoTallerBahena.sln` en Visual Studio.
3. Selecciona **Windows Machine** como destino y ejecuta el proyecto (`F5`).

La base de datos SQLite (`taller.db`) se crea automáticamente la primera vez que se abre la aplicación, así que no hace falta configurar ningún servidor.

## Capturas

<!-- Agrega tus capturas en la carpeta docs/capturas y ajusta los nombres de archivo -->
| Inicio | Panel de control |
|---|---|
| ![Inicio](<img width="1916" height="976" alt="image" src="https://github.com/user-attachments/assets/432d6492-7e0d-418e-877d-92ab65d07826" />
) | ![Panel de control](<img width="1917" height="955" alt="image" src="https://github.com/user-attachments/assets/beec89c0-379f-4b66-a55e-f9836a220e6d" />
) |

| Detalle de cliente | Registro de servicio |
|---|---|
| ![Detalle de cliente](<img width="1890" height="966" alt="image" src="https://github.com/user-attachments/assets/d15679f9-b231-49fc-bc35-0b11d3c784b8" />
) | ![Servicio](<img width="1872" height="865" alt="image" src="https://github.com/user-attachments/assets/cd3ffc18-2db7-447c-9bc1-9f365e0676ef" />
) |

## Autores

Proyecto desarrollado en equipo por:

- **Aldair Roman Barrera**: participé en el desarrollo de todo el sistema y fui responsable de los módulos de **Clientes, Carros, Pagos y Refaccionarias**.
- **Ares Alejandro Ávila Carvajal**

Desarrollado para el Taller Mecánico Bahena como proyecto de estadía de TSU en la Universidad Tecnológica de la Región Norte de Guerrero.
