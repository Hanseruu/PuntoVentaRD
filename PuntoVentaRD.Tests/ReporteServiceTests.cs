
using NUnit.Framework;
using PuntoVentaRD.Core;

namespace PuntoVentaRD.Tests
{
    public class ReporteServiceTests
    {
        [Test]
        public void CalcularTotalVentas()
        {
            var reporte = new ReporteService();

            decimal total = reporte.CalcularTotal(100, 50);

            Assert.AreEqual(150, total);
        }
    }
}
