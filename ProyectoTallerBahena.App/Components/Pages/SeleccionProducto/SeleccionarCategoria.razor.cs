using Microsoft.AspNetCore.Components;
using ProyectoTallerBahena.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.App.Components.Pages.SeleccionProducto
{
    public partial class SeleccionarCategoria
    {
        [Inject]
        public NavigationManager NavigationManager { get; set; }
        protected void Seleccionarcategoria(CategoriaEnum categoria)
        {
            NavigationManager.NavigateTo($"/servicios/seleccionar-productos?categoria={(int)categoria}");
        }

        protected void Volver()
        {
            NavigationManager.NavigateTo("/agregarservicios");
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
