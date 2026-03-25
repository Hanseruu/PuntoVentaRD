
using NUnit.Framework;
using PuntoVentaRD.Core;
using System;

namespace PuntoVentaRD.Tests
{
    public class ProductoTests
    {
        [Test]
        public void CrearProducto_Valido()
        {
            var producto = new Producto("Cafe", 50, 10);

            Assert.AreEqual("Cafe", producto.Nombre);
            Assert.AreEqual(50, producto.Precio);
            Assert.AreEqual(10, producto.Cantidad);
        }

        [Test]
        public void CrearProducto_NombreVacio()
        {
            Assert.Throws<ArgumentException>(() =>
            {
                var producto = new Producto("", 50, 10);
            });
        }
    }
}
