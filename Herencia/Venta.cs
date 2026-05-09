using System;
using System.Collections.Generic;

namespace Herencia
{
    internal class Venta
    {
        private int IdVenta { get; set; }
        private DateTime Fecha { get; set; }
        private Empleado Empleado { get; set; }
        private Cliente Cliente { get; set; }
        private List<VentaDetalle> Detalles { get; set; }

        public Venta(int idVenta, Empleado empleado, Cliente cliente)
        {
            IdVenta = idVenta;
            Fecha = DateTime.Now;
            Empleado = empleado;
            Cliente = cliente;
            Detalles = new List<VentaDetalle>();
        }

        public void AgregarDetalle(VentaDetalle detalle)
        {
            Detalles.Add(detalle);
        }

        public decimal CalcularTotal()
        {
            decimal total = 0;
            foreach (var detalle in Detalles)
            {
                total += detalle.CalcularSubtotal();
            }
            return total;
        }

        public string ObtenerInformacion()
        {
            return $"Venta ID: {IdVenta}, Fecha: {Fecha}, Empleado: {Empleado}, Cliente: {Cliente}, Total: {CalcularTotal()}";
        }
    }
}