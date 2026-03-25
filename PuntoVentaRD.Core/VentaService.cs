
using System;

namespace PuntoVentaRD.Core
{
    public class VentaService
    {
        public void RegistrarVenta(Producto producto, int cantidad)
        {
            if (cantidad > producto.Cantidad)
                throw new Exception("Inventario insuficiente");

            producto.Cantidad -= cantidad;
        }
    }
}
