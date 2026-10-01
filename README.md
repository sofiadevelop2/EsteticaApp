# AMELIA

Sistema de gestión de escritorio desarrollado para administrar operaciones comerciales, atención, turnos, clientes, productos, caja, reportes y procesos internos desde una interfaz moderna y centralizada.

> Este repositorio contiene el código fuente y los scripts de base de datos del proyecto para su revisión técnica.  
> Las credenciales reales, los datos de clientes y la configuración local no forman parte del repositorio.

## Objetivo

AMELIA fue diseñado para resolver la gestión diaria de un negocio desde una aplicación de escritorio clara, mantenible y segura, separando responsabilidades entre presentación, reglas de negocio, entidades y acceso a datos.

El foco del sistema está en facilitar operaciones frecuentes, reducir errores manuales y mantener una base preparada para crecer sin mezclar lógica crítica dentro de la interfaz.

## Funcionalidades principales

- Gestión de clientes.
- Gestión de productos y servicios.
- Agenda, turnos y estados operativos.
- Caja, ventas y saldos.
- Reportes y exportaciones.
- Usuarios, roles y permisos.
- Auditoría de operaciones relevantes.
- Interfaz visual moderna con tema unificado.
- Validaciones de negocio antes de operaciones sensibles.

## Stack técnico

- C#
- .NET 8
- Windows Forms
- SQL Server
- Entity Framework Core
- Dapper
- Guna UI / Krypton Toolkit
- BCrypt / Argon2 para seguridad de credenciales
- Arquitectura por capas

## Arquitectura general

El sistema está organizado por responsabilidades:

Presentación   -> formularios, componentes visuales y experiencia de usuario
Negocio        -> reglas, validaciones y coordinación de operaciones
Datos          -> persistencia, consultas y conexión con base de datos
Entidades      -> modelos principales del dominio
Esta separación permite mantener la lógica de negocio fuera de las pantallas y reducir el acoplamiento entre interfaz, datos y reglas internas.

Diseño visual
AMELIA utiliza una paleta visual propia basada en tonos claros, azules grisáceos, verdes suaves y estados semánticos para mejorar lectura, consistencia y usabilidad.

La interfaz fue pensada para escritorio: formularios claros, tablas legibles, botones consistentes, estados visibles y navegación directa.

Seguridad y privacidad
No se publican credenciales reales.
No se incluyen datos reales de clientes, ventas o usuarios.
No se expone la estructura completa de la base de datos.
No se publica lógica interna sensible.
Las claves y configuraciones locales se mantienen fuera del repositorio.
El proyecto conserva todos los derechos de autor.

Estado
Proyecto en desarrollo activo, con módulos principales implementados y mejoras continuas sobre experiencia de usuario, seguridad, reportes y mantenibilidad.

Propiedad intelectual
Copyright © 2026.
Este proyecto es propietario.
No se concede permiso para copiar, redistribuir, revender, modificar o utilizar el código fuente sin autorización expresa del autor.
This software and its source code are proprietary and confidential.
No permission is granted to copy, modify, distribute, sublicense, sell, publish,
or use this software, in whole or in part, without prior written authorization
from the copyright holder.
