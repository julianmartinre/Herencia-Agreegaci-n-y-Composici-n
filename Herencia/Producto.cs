namespace Herencia
{
    internal class Producto
    {
        public int IdProducto { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }

        public Producto(int idProducto, string nombre, decimal precio)
        {
            IdProducto = idProducto;
            Nombre = nombre;
            Precio = precio;
        }

        public override string ToString()
        {
            return $"Producto: {Nombre}, Precio: {Precio}";
        }
    }
}