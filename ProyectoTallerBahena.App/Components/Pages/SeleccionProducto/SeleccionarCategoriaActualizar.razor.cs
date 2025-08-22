using Microsoft.AspNetCore.Components;
using ProyectoTallerBahena.App.Contracts.Services;
using ProyectoTallerBahena.App.Dto;
using ProyectoTallerBahena.Shared.Domain;
using ProyectoTallerBahena.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.App.Components.Pages.SeleccionProducto
{
    public partial class SeleccionarCategoriaActualizar
    {
        [Inject]
        public NavigationManager NavigationManager { get; set; }
        [Parameter]
        public int Id { get; set; }
        [Inject]
        public IServicioService servicioService { get; set; }
        public Servicio Servicio { get; set; }
        [Inject]
        public ServicioState ServicioState { get; set; }

        protected override async Task OnInitializedAsync()
        {
            Servicio = await servicioService.ObtenerServicioPorIdAsync(Id);
        }
        protected void Seleccionarcategoria(CategoriaEnum categoria)
        {
            if (Servicio != null)
            {
                ServicioState.ServicioActual = Servicio;
            }
            NavigationManager.NavigateTo($"/servicios/seleccionar-productos-actualizar?categoria={(int)categoria}");
        }

        protected void Volver()
        {
            if (ServicioState.ServicioActual != null)
            {
                NavigationManager.NavigateTo($"/servicios/editar/{ServicioState.ServicioActual.Id}");
            }
        }
        private string GetCategoriaImagen(CategoriaEnum categoria)
        {
            return categoria switch
            {
                CategoriaEnum.Frenos => "images/frenos.jpg",
                CategoriaEnum.Suspension => "images/suspension.jpg",
                CategoriaEnum.Motor => "images/motor.jpg",
                CategoriaEnum.Enfriamiento => "images/enfriamiento.jpg",
                CategoriaEnum.Carburacion => "images/carburacion.jpg",
                CategoriaEnum.Direccion => "images/direccion.jpg",
                CategoriaEnum.Diferencial => "images/diferencial.jpg",
                CategoriaEnum.Encendido => "images/Encendido.png",
                CategoriaEnum.FuelInjection => "images/fuel.png",
                CategoriaEnum.Transmision => "images/transmision.jpg",
                CategoriaEnum.Miscelaneos => "images/miscelaneos.png",
                _ => "images/default.jpg"
            };
        }

    }
}
