
using System;

namespace PuntoVentaRD.Core
{
    public class Producto
    {
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }

        public Producto(string nombre, decimal precio, int cantidad)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("Nombre obligatorio");

            if (precio <= 0)
                throw new ArgumentException("Precio invalido");

            Nombre = nombre;
            Precio = precio;
            Cantidad = cantidad;
        }
    }
}
