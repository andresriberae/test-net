# FarmacorpPOS - Sistema de Punto de Venta para Farmacias

## Tabla de Contenidos

- [Descripción](#-descripción)
- [Características](#-características)
- [Tecnologías](#-tecnologías)
- [Estructura del Proyecto](#-estructura-del-proyecto)
- [Requisitos Previos](#-requisitos-previos)
- [Instalación y Configuración](#-instalación-y-configuración)
- [Comandos Útiles](#-comandos-útiles)
- [Base de Datos](#-base-de-datos)
- [Contribución](#-contribución)
- [Licencia](#-licencia)

---

## Descripción

**FarmacorpPOS** es un sistema de punto de venta (POS) moderno y escalable, diseñado específicamente para farmacias. Desarrollado con **.NET 10** y **C# 14**, implementa una arquitectura limpia basada en **Domain-Driven Design (DDD)** y los principios **SOLID** para garantizar mantenibilidad, extensibilidad y alto rendimiento.

### Objetivo

Proporcionar una solución robusta para la gestión de ventas, inventario, clientes y reportes en farmacias, con soporte para múltiples sucursales y usuarios.

---

## Características

- **Gestión de Ventas** - Procesamiento rápido de ventas con soporte para múltiples métodos de pago
- **Control de Inventario** - Seguimiento en tiempo real de stock, lotes y fechas de vencimiento
- **Gestión de Clientes** - Registro de clientes, historial de compras y programas de fidelización
- **Módulo de Reportes** - Reportes de ventas, inventario, ganancias y pérdidas
- **Autenticación y Roles** - Sistema de usuarios con roles (Administrador, Vendedor, Gerente)
- **Arquitectura Limpia** - Separación clara de responsabilidades siguiendo DDD
- **API RESTful** - Endpoints documentados para integración con otros sistemas
- **Soporte Multi-sucursal** - Gestión centralizada de múltiples sucursales

---

## Tecnologías

### Framework y Lenguaje
| Tecnología | Versión | Descripción |
|------------|---------|-------------|
| [.NET](https://dotnet.microsoft.com/download/dotnet/10.0) | 10.0 | Framework principal |
| [C#](https://docs.microsoft.com/en-us/dotnet/csharp/) | 14 | Lenguaje de programación |
| [ASP.NET Core](https://docs.microsoft.com/en-us/aspnet/core) | 10.0 | Framework web |

### Base de Datos y ORM
| Tecnología | Versión | Descripción |
|------------|---------|-------------|
| [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/) | 10.0.x | ORM para acceso a datos |
| [SQL Server](https://www.microsoft.com/en-us/sql-server) | 2022 | Motor de base
