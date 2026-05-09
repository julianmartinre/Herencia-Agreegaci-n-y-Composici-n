using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herencia
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Empleado empleado = new Empleado(1, "Juan Pérez", "Gerente", 50000m);
            Cliente cliente = new Cliente(2, "María Gómez", "maria@gmail.com", "11221122");

            Producto productoA = new Producto(1, "Producto A", 100m);
            Producto productoB = new Producto(2, "Producto B", 200m);

            Venta venta = new Venta(1, empleado, cliente);
            venta.AgregarDetalle(new VentaDetalle(1, productoA, 10));
            venta.AgregarDetalle(new VentaDetalle(2,productoB, 20));

            Console.WriteLine($"{venta.ObtenerInformacion()}");
        }
    }
}
