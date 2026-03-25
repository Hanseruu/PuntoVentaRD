
using NUnit.Framework;
using PuntoVentaRD.Core;
using System;

namespace PuntoVentaRD.Tests
{
    public class VentaServiceTests
    {
        [Test]
        public void RegistrarVenta_ReduceInventario()
        {
            var producto = new Producto("Cafe", 50, 10);
            var servicio = new VentaService();

            servicio.RegistrarVenta(producto, 2);

            Assert.AreEqual(8, producto.Cantidad);
        }

        [Test]
        public void Venta_SinInventario()
        {
            var producto = new Producto("Cafe", 50, 2);
            var servicio = new VentaService();

            Assert.Throws<Exception>(() =>
            {
                servicio.RegistrarVenta(producto, 5);
            });
        }
    }
}
