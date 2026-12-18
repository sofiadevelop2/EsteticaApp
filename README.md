# AMELIA

Sistema de gestión de escritorio para un centro de estética: agenda y turnos, clientes, servicios, productos, ventas, caja y reportes, todo desde una sola aplicación.

**Autora:** Sofía De León · [Portfolio](https://sofia-de-leon.vercel.app) · [LinkedIn](https://www.linkedin.com/in/sofiadevleon)

> Desarrollado entre marzo y agosto de 2025. Está en producción en un negocio real desde julio de 2025.
> El código se subió a GitHub en 2026, por eso las fechas de los commits son posteriores.

![Agenda de turnos](docs/capturas/amelia-agenda.webp)

## Objetivo

Resolver la gestión diaria de un negocio desde una aplicación de escritorio clara, mantenible y segura, separando presentación, reglas de negocio, entidades y acceso a datos.

El foco está en las operaciones frecuentes: reducir errores manuales y mantener una base preparada para crecer sin mezclar lógica crítica dentro de la interfaz.

## Funcionalidades principales

- Gestión de clientes, con historial, deudas y alertas (por ejemplo, alergias).
- Gestión de productos y servicios.
- Agenda, turnos y estados operativos.
- Caja, ventas y saldos.
- Reportes y exportaciones.
- Usuarios, roles y permisos.
- Auditoría de operaciones relevantes.
- Validaciones de negocio antes de operaciones sensibles.

## Capturas

Todas las capturas usan datos de prueba.

| Clientes | Servicios |
| --- | --- |
| ![Clientes](docs/capturas/amelia-clientes.webp) | ![Servicios](docs/capturas/amelia-servicios.webp) |
| **Venta** | **Caja** |
| ![Venta](docs/capturas/amelia-venta.webp) | ![Caja](docs/capturas/amelia-caja.webp) |
| **Reportes** | |
| ![Reportes](docs/capturas/amelia-reportes.webp) | |

## Stack técnico

- C# y .NET 8
- Windows Forms
- SQL Server
- Entity Framework Core y Dapper
- Guna UI / Krypton Toolkit
- BCrypt / Argon2 para las credenciales
- Arquitectura por capas

## Arquitectura general

El sistema está organizado en capas, cada una en su propio proyecto:

```text
CapaPresentacion  -> formularios, componentes visuales y experiencia de usuario
CapaDeNegocio     -> reglas, validaciones y coordinación de operaciones
CapaDeDatos       -> persistencia, consultas y conexión con la base de datos
CapaEntidad       -> modelos principales del dominio
```

Así la lógica de negocio queda fuera de las pantallas y se reduce el acoplamiento entre interfaz, datos y reglas internas.

## Diseño visual

AMELIA usa una paleta propia de tonos claros, azules grisáceos, verdes suaves y colores semánticos para los estados, pensada para mejorar la lectura y la consistencia.

La interfaz está pensada para escritorio: formularios claros, tablas legibles, botones consistentes, estados visibles y navegación directa.

## Seguridad y privacidad

- No se publican credenciales reales.
- No se incluyen datos reales de clientes, ventas ni usuarios. Los scripts de `Scripts/` y `database_schema.sql` crean solo la estructura y datos de prueba.
- Las contraseñas se guardan con hash (BCrypt / Argon2), nunca en texto plano.
- Las claves y la configuración local quedan fuera del repositorio.

## Estado

En producción desde julio de 2025, con los módulos principales terminados. Sigo haciendo mejoras de experiencia de usuario, seguridad, reportes y mantenibilidad.

## Propiedad intelectual

Copyright © 2025-2026 Sofía De León. Todos los derechos reservados.

Este proyecto es propietario. No se concede permiso para copiar, redistribuir, revender, modificar ni utilizar el código fuente sin autorización expresa de la autora.

This software and its source code are proprietary and confidential. No permission is granted to copy, modify, distribute, sublicense, sell, publish, or use this software, in whole or in part, without prior written authorization from the copyright holder.
