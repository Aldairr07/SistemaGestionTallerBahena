using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.App.Dto
{
    public class SeleccionProductoService
    {
        public List<ProductoConCantidad> ProductosSeleccionados { get; set; } = new();

        public void Limpiar() => ProductosSeleccionados.Clear();

        public void AgregarProducto(ProductoConCantidad producto)
        {
            var existente = ProductosSeleccionados
                .FirstOrDefault(p => p.ProductoId == producto.ProductoId);

            if (existente != null)
            {
                existente.Cantidad += producto.Cantidad;
            }
            else
            {
                ProductosSeleccionados.Add(producto);
            }
        }
    }
}
