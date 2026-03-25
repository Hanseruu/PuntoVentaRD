🛒 Punto de Venta RD

Sistema de punto de venta para pequeños comerciantes dominicanos, desarrollado con la metodología Test Driven Development (TDD).

# 📌 ¿Qué es Punto de Venta RD?

**Punto de Venta RD** es una aplicación orientada a pequeños negocios como tiendas de barrio, quioscos y feriantes. Permite digitalizar operaciones básicas del día a día:

- 📦 Registrar productos con nombre, precio y cantidad
- 🧾 Registrar ventas y reducir el inventario automáticamente
- 📊 Generar reportes simples de ingresos
- ⚠️ Controlar el inventario disponible

---

## 🏗️ Estructura del Proyecto

```
PuntoVentaRD/
├── 📁 PuntoVentaRD.Core/         # Lógica principal del sistema
│   ├── Producto.cs               # Modelo de producto
│   ├── VentaService.cs           # Servicio de ventas
│   └── ReporteService.cs         # Servicio de reportes
│
├── 📁 PuntoVentaRD.Tests/        # Pruebas automatizadas (NUnit)
│   ├── ProductoTests.cs          # Pruebas del modelo Producto
│   ├── VentaServiceTests.cs      # Pruebas del servicio de ventas
│   └── ReporteServiceTests.cs    # Pruebas del servicio de reportes
│
├── 📁 .github/workflows/
│   └── ci-pipeline.yml           # Pipeline de CI/CD
│
└── PuntoVentaRD.sln              # Solución de Visual Studio
```
## 🧪 Metodología TDD

Este proyecto fue desarrollado siguiendo el ciclo **Red → Green → Refactor**:

```
1. 🔴 Escribir una prueba que falle
2. ✅ Escribir el código mínimo para que pase
3. ♻️  Refactorizar manteniendo las pruebas en verde
```

---
