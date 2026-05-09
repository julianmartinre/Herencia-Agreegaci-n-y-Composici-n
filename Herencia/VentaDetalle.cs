using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herencia
{
    internal class VentaDetalle
    {
        private int IdVentaDetalle { get; set; }
        private Producto Producto { get; set; }
        private int Cantidad { get; set; }

        public VentaDetalle(int idVentaDetalle, Producto producto, int cantidad)
        {
            IdVentaDetalle = idVentaDetalle;
            Producto = producto;
            Cantidad = cantidad;
        }

        public decimal CalcularSubtotal()
        {
            return Producto.Precio * Cantidad;
        }
    }
}