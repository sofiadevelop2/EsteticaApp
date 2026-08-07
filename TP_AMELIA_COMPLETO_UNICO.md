# TP AMELIA - Documento unico completo

Este archivo consolida la especificacion de requerimientos, actores, roles, matriz de casos de uso, flujos, diagramas de caso de uso, diagramas de secuencia, diagrama entidad-relacion y diagrama de clases del sistema AMELIA.

---

# AMELIA - Actualizacion de Especificacion de Requerimientos

Documento preparado para copiar/pegar en la carpeta del TP. Refleja el sistema actual: aplicacion de escritorio WinForms en C# .NET, arquitectura en capas, Entity Framework Core y SQL Server.

---

## 1. Alcance actualizado del sistema

El Sistema de Gestion Integral AMELIA digitaliza la operatoria de una estetica, reemplazando registros manuales por una base de datos relacional y una interfaz de escritorio. El sistema administra agenda, clientes, profesionales, servicios, productos, ventas, caja, usuarios, permisos, auditoria y reportes.

El sistema trabaja con arquitectura en capas:

- **Capa de Presentacion:** formularios WinForms, navegacion, grillas, carga de datos y mensajes al usuario.
- **Capa de Negocio:** validaciones, reglas de caja, agenda, ventas, stock, usuarios, permisos y auditoria.
- **Capa de Datos:** repositorios, contexto Entity Framework y persistencia SQL Server.
- **Capa de Entidades:** modelos de dominio, DTOs, enums y constantes compartidas.

Esta separacion evita que la interfaz acceda directamente a la base de datos y permite modificar pantallas sin romper reglas de negocio.

---

## 2. Requerimientos funcionales actualizados

### RF-01 - Autenticacion y seguridad

El sistema debe permitir el inicio de sesion mediante usuario y contrasena. Las contrasenas deben almacenarse en forma encriptada mediante hash seguro. El acceso a funcionalidades debe depender del rol asignado.

Reglas principales:

- Usuarios con rol Administrador, Recepcionista o Profesional.
- Usuario con patron alfanumerico y guion bajo.
- DNI obligatorio y unico para usuarios.
- Telefono unico para usuarios.
- Recuperacion de contrasena por email mediante token numerico.
- Auditoria de operaciones sensibles.

### RF-02 - Gestion de usuarios y roles

El Administrador debe poder crear, consultar, editar, activar, desactivar y eliminar usuarios cuando las reglas del sistema lo permitan.

Reglas principales:

- No se puede dejar el sistema sin al menos un Administrador activo.
- Un usuario no puede cambiar su propio rol.
- No se puede cambiar el rol de un usuario que tiene una caja abierta.
- El DNI de usuario debe ser unico.
- El reseteo administrativo de contrasena genera una clave temporal.

### RF-03 - Gestion de clientes

El sistema debe permitir administrar clientes con datos personales, contacto, DNI, limite de credito, historial, datos clinicos y consentimiento informado.

Reglas principales:

- DNI obligatorio y unico para clientes.
- Validacion de formato de DNI argentino.
- Email y telefono se validan segun formato y duplicados existentes.
- El historial incluye reservas, ventas, deuda calculada, alergias, condiciones, preferencias y consentimiento informado.
- La deuda no se almacena como saldo fijo: se calcula desde ventas pendientes y reservas vencidas sin pagar.

### RF-04 - Gestion de profesionales

El sistema debe permitir administrar profesionales, sus datos personales, horarios laborales y servicios que pueden realizar.

Reglas principales:

- DNI obligatorio y unico.
- Email y telefono obligatorios.
- Un profesional puede tener horarios por dia de la semana.
- Un profesional puede estar asociado a uno o mas servicios.
- La agenda valida disponibilidad por profesional.

### RF-05 - Gestion de servicios

El sistema debe permitir administrar servicios ofrecidos por la estetica, incluyendo nombre, precio, duracion, categoria y productos asociados como insumos.

Reglas principales:

- Precio mayor a cero.
- Duracion entre 1 y 480 minutos.
- Nombre unico dentro de la categoria.
- Categoria activa y valida.
- Un servicio puede tener productos asociados para consumo interno automatico.

### RF-06 - Gestion de productos e inventario

El sistema debe permitir administrar productos, marcas, categorias, formatos, precios, stock, vencimiento y uso del producto.

Reglas principales:

- Stock inicial genera movimiento "Carga Inicial".
- Ajuste manual genera movimiento "Ajuste Manual".
- Un producto puede estar marcado como vendible al publico.
- Un producto puede estar marcado como insumo de uso interno.
- El sistema registra movimientos de stock por ventas, ajustes y consumos internos.

### RF-07 - Agenda y reservas

El sistema debe permitir visualizar la agenda semanal, crear reservas, editar reservas, cancelar reservas, crear bloqueos horarios y cobrar turnos.

Reglas principales:

- La agenda se organiza por profesional, fecha y horario.
- Se valida que cliente, servicio y profesional esten activos.
- Se valida horario laboral del profesional si esta configurado.
- Se evita solapamiento por profesional.
- Dos profesionales pueden atender en el mismo horario.
- Un mismo cliente puede tener mas de un turno el mismo dia.
- Al cobrar una reserva se genera una venta y se descuentan insumos del servicio.

### RF-08 - Ventas, pagos y deuda

El sistema debe permitir vender productos y servicios desde un carrito, aplicar descuento, registrar pagos por uno o varios metodos y administrar deuda del cliente.

Reglas principales:

- Venta de productos a consumidor final sin cliente obligatorio.
- Cliente obligatorio si la venta incluye servicios.
- Metodos de pago: Efectivo, Debito, Transferencia y QR.
- Cuenta corriente o fiado no es metodo de pago: es resultado de pago parcial.
- Si queda saldo pendiente, se registra deuda del cliente.
- Se valida limite de credito del cliente.
- Se valida stock actual antes de confirmar.
- La operacion se registra de forma atomica: venta, detalle, pagos, stock, caja y estado del cliente.

### RF-09 - Abonos

El sistema debe permitir registrar abonos sobre ventas pendientes.

Reglas principales:

- Si el abono es en efectivo debe existir caja abierta.
- El abono actualiza el estado de la venta.
- El sistema genera comprobante de abono.
- El pago queda registrado en SalePayments y en el estado de cuenta del cliente.

### RF-10 - Anulacion de ventas

El sistema debe permitir anular ventas bajo reglas estrictas de caja y auditoria.

Reglas principales:

- Pueden anular Administrador y Recepcionista.
- La Recepcionista debe ingresar motivo obligatorio.
- Debe existir una caja abierta.
- Solo se puede anular una venta perteneciente a la sesion de caja abierta.
- La anulacion repone stock.
- Si hubo pago en efectivo, registra egreso de caja.
- La venta queda con estado ANULADA.

### RF-11 - Caja por sesiones

El sistema debe permitir abrir, operar, cerrar y consultar sesiones de caja.

Reglas principales:

- La caja es por sesion, no necesariamente por dia calendario.
- Un usuario no puede tener dos cajas abiertas al mismo tiempo.
- La apertura registra fondo inicial y movimiento de apertura.
- Ingresos y egresos se registran con metodo de pago.
- El arqueo compara el efectivo fisico contra el efectivo esperado.
- Transferencias, tarjetas y QR se informan por separado; no forman parte del efectivo contado.
- Al cerrar se guarda saldo reportado, saldo del sistema y diferencia.

### RF-12 - Reportes y auditoria

El sistema debe permitir consultar reportes de ventas, caja, productos, clientes y auditoria.

Reglas principales:

- Los reportes se generan desde datos historicos.
- Las operaciones criticas deben quedar auditadas.
- La auditoria registra usuario, fecha, modulo, accion y detalle.

---

## 3. Actores del sistema

| Actor | Rol | Responsabilidad |
|---|---|---|
| Administrador | Administrador General | Accede a todos los modulos y operaciones criticas. |
| Recepcionista | Operador administrativo | Gestiona agenda, clientes, ventas, cobros y caja operativa. |
| Profesional | Operador de atencion | Consulta agenda propia y datos operativos permitidos. |
| Sistema | Actor interno | Ejecuta validaciones, calculos, auditoria, stock, tickets y persistencia. |
| Servicio de Email | Actor externo | Envia codigos de recuperacion de contrasena. |
| Base de Datos | Actor tecnico | Persiste usuarios, clientes, reservas, ventas, stock, caja y auditoria. |

**Nota:** la matriz completa por rol y los diagramas de caso de uso con todos los actores estan incluidos mas adelante en este mismo documento unico.

---

## 4. Matriz actualizada de casos de uso

| Codigo | Caso de uso | Actores |
|---|---|---|
| AG-01 | Visualizar Agenda Semanal | Administrador, Recepcionista, Profesional |
| AG-02 | Crear Nueva Reserva | Administrador, Recepcionista |
| AG-03 | Editar Reserva Existente | Administrador, Recepcionista |
| AG-04 | Cancelar Reserva | Administrador, Recepcionista |
| AG-05 | Crear Bloqueo Horario | Administrador, Recepcionista |
| AG-06 | Cobrar Reserva | Administrador, Recepcionista |
| CL-01 | Consultar y Buscar Clientes | Administrador, Recepcionista |
| CL-02 | Crear Nuevo Cliente | Administrador, Recepcionista |
| CL-03 | Editar Cliente Existente | Administrador, Recepcionista |
| CL-04 | Desactivar Cliente | Administrador |
| CL-05 | Eliminar Cliente | Administrador |
| CL-06 | Ver Historial de Cliente | Administrador, Recepcionista |
| SV-01 | Consultar y Buscar Servicios | Administrador, Recepcionista, Profesional |
| SV-02 | Crear Nuevo Servicio | Administrador |
| SV-03 | Editar Servicio Existente | Administrador |
| SV-04 | Desactivar Servicio | Administrador |
| SV-05 | Eliminar Servicio | Administrador |
| SV-06 | Gestionar Categorias de Servicios | Administrador |
| PD-01 | Consultar y Buscar Productos | Administrador, Recepcionista, Profesional restringido |
| PD-02 | Crear Nuevo Producto | Administrador |
| PD-03 | Editar Producto Existente | Administrador |
| PD-04 | Desactivar Producto | Administrador |
| PD-05 | Eliminar Producto | Administrador |
| PD-06 | Gestionar Marcas, Categorias y Formatos | Administrador |
| VT-01 | Realizar Venta | Administrador, Recepcionista |
| VT-02 | Registrar Consumo Interno | Administrador, Recepcionista, Profesional segun permiso |
| VT-03 | Registrar Abono | Administrador, Recepcionista |
| VT-04 | Consultar y Anular Ventas Facturadas | Administrador, Recepcionista |
| VT-05 | Generar Ticket | Administrador, Recepcionista |
| VT-06 | Reimprimir Ticket | Administrador, Recepcionista |
| CJ-01 | Abrir Caja | Administrador, Recepcionista |
| CJ-02 | Registrar Ingreso o Egreso | Administrador, Recepcionista |
| CJ-03 | Cerrar y Arquear Caja | Administrador, Recepcionista |
| CJ-04 | Consultar Historial de Caja | Administrador, Recepcionista |
| PF-01 | Consultar y Buscar Profesionales | Administrador, Recepcionista |
| PF-02 | Crear Nuevo Profesional | Administrador |
| PF-03 | Editar Profesional | Administrador |
| PF-04 | Consultar Agenda Individual | Administrador, Recepcionista, Profesional |
| PF-05 | Desactivar Profesional | Administrador |
| PF-06 | Eliminar Profesional | Administrador |
| US-01 | Autenticacion de Usuario | Todos |
| US-02 | Consultar y Buscar Usuarios | Administrador |
| US-03 | Crear Nuevo Usuario | Administrador |
| US-04 | Editar y Cambiar Estado | Administrador |
| US-05 | Recuperar y Restablecer Contrasena | Todos |
| US-06 | Desactivar Usuario | Administrador |
| US-07 | Eliminar Usuario | Administrador |

---

## 5. Flujos de casos de uso actualizados

### VT-01 - Realizar Venta

**Descripcion:** Procesa la venta de productos y/o servicios con calculo de totales, descuento, pago multi-metodo y manejo de saldo deudor.

**Actores:** Administrador, Recepcionista.

**Precondicion:** Usuario autenticado. Debe existir caja abierta si se registra pago en efectivo.

**Secuencia normal:**

1. El usuario accede al modulo Ventas o llega desde Agenda al cobrar una reserva.
2. El sistema muestra el carrito de ventas.
3. El usuario selecciona cliente, si corresponde.
4. El usuario agrega productos y/o servicios.
5. El sistema recalcula subtotal, descuento y total.
6. El usuario registra uno o varios pagos: Efectivo, Debito, Transferencia o QR.
7. El usuario confirma la operacion.
8. El sistema valida cliente activo, productos activos, servicios activos, stock disponible y limite de credito.
9. El sistema registra la venta, detalle, pagos, movimientos de stock y movimientos de caja.
10. El sistema actualiza el estado de la venta como PAGADO o PENDIENTE.
11. El sistema genera comprobante PDF y limpia el carrito.

**Escenarios alternativos:**

- Si la venta contiene servicios y no hay cliente seleccionado, el sistema exige seleccionar cliente.
- Si el stock es insuficiente, la venta se bloquea.
- Si la deuda proyectada supera el limite de credito, la venta se bloquea.
- Si el pago es parcial, la venta queda PENDIENTE y el saldo se registra como deuda.
- Si falla el PDF, la venta queda registrada y se informa el problema.

**Postcondicion:** Venta registrada, stock actualizado, caja actualizada y estado de cuenta del cliente recalculado.

### VT-04 - Consultar y Anular Venta

**Descripcion:** Permite consultar ventas facturadas y anular una venta cuando pertenece a la sesion de caja abierta.

**Actores:** Administrador, Recepcionista.

**Precondicion:** Usuario autenticado, venta existente y caja abierta.

**Secuencia normal:**

1. El usuario ingresa a Ventas Facturadas.
2. El sistema muestra ventas filtrables por rango de fechas.
3. El usuario selecciona una venta y presiona Anular.
4. Si el usuario es Recepcionista, el sistema solicita motivo obligatorio.
5. El sistema valida que exista caja abierta.
6. El sistema valida que la venta pertenezca a la sesion de caja abierta.
7. El sistema cambia la venta a estado ANULADA.
8. El sistema repone el stock de los productos vendidos.
9. El sistema registra egreso en caja por pagos en efectivo.
10. El sistema registra auditoria de la anulacion.

**Escenarios alternativos:**

- Si no hay caja abierta, se rechaza la anulacion.
- Si la venta pertenece a una caja cerrada, se rechaza la anulacion.
- Si la Recepcionista no ingresa motivo, se cancela la operacion.

**Postcondicion:** Venta anulada, stock repuesto, caja ajustada y accion auditada.

### CJ-01 - Abrir Caja

**Descripcion:** Inicia una sesion de caja para registrar operaciones financieras.

**Actores:** Administrador, Recepcionista.

**Precondicion:** Usuario autenticado sin caja abierta propia.

**Secuencia normal:**

1. El usuario accede al modulo Caja.
2. El usuario selecciona Abrir Caja.
3. El sistema solicita fondo inicial.
4. El usuario informa el monto inicial.
5. El sistema valida que el usuario no tenga otra caja abierta.
6. El sistema crea la sesion de caja.
7. El sistema registra movimiento de apertura.

**Escenarios alternativos:**

- Si el usuario ya tiene caja abierta, el sistema bloquea la apertura.
- Si el monto inicial es invalido, se solicita correccion.

**Postcondicion:** Caja abierta y disponible para registrar movimientos.

### CJ-02 - Registrar Ingreso o Egreso

**Descripcion:** Registra movimientos manuales de dinero asociados a una sesion de caja.

**Actores:** Administrador, Recepcionista.

**Precondicion:** Debe existir caja abierta.

**Secuencia normal:**

1. El usuario ingresa al modulo Caja.
2. Selecciona Registrar Ingreso o Registrar Egreso.
3. El sistema solicita monto, descripcion y metodo de pago.
4. El usuario confirma.
5. El sistema valida caja abierta y datos obligatorios.
6. El sistema registra el movimiento.
7. El sistema actualiza el resumen de caja.

**Escenarios alternativos:**

- Si no hay caja abierta, el sistema bloquea el registro.
- Si faltan datos obligatorios, solicita correccion.

**Postcondicion:** Movimiento financiero registrado en la sesion correspondiente.

### CJ-03 - Cerrar y Arquear Caja

**Descripcion:** Cierra la sesion de caja comparando el efectivo fisico declarado contra el efectivo esperado del sistema.

**Actores:** Administrador, Recepcionista.

**Precondicion:** Debe existir caja abierta.

**Secuencia normal:**

1. El usuario accede a Cierre de Caja.
2. El sistema muestra desglose por metodo de pago.
3. El sistema solicita declarar el efectivo fisico contado.
4. El usuario ingresa el efectivo contado.
5. El sistema calcula efectivo esperado: fondo inicial + ingresos en efectivo - egresos en efectivo.
6. El sistema compara efectivo declarado contra efectivo esperado.
7. El sistema determina diferencia: exacto, sobrante o faltante.
8. El usuario confirma cierre.
9. El sistema guarda saldo reportado, saldo del sistema y diferencia.
10. El sistema registra movimiento de cierre y marca la caja como cerrada.

**Escenarios alternativos:**

- Si no hay caja abierta, el sistema informa que no se puede cerrar.
- Si el usuario cancela, la caja permanece abierta.

**Postcondicion:** Sesion cerrada e inmutable para nuevos movimientos.

### US-05 - Recuperar y Restablecer Contrasena

**Descripcion:** Permite recuperar acceso mediante codigo enviado por email.

**Actores:** Todos los usuarios, Servicio de Email.

**Precondicion:** El usuario debe tener email registrado.

**Secuencia normal:**

1. El usuario selecciona "Olvidaste tu contrasena" en el Login.
2. El usuario ingresa su email.
3. El sistema genera token numerico de 6 digitos.
4. El sistema guarda el token con vencimiento de 15 minutos.
5. El sistema envia el token por email.
6. El usuario ingresa token y nueva contrasena.
7. El sistema valida existencia y vigencia del token.
8. El sistema actualiza la contrasena con hash seguro.
9. El sistema consume/elimina el token.

**Escenarios alternativos:**

- Si el email no existe, el sistema no revela informacion sensible.
- Si el token expiro o es invalido, se rechaza el restablecimiento.
- El Administrador puede resetear contrasena desde gestion de usuarios con clave temporal.

**Postcondicion:** Usuario recupera acceso con nueva contrasena encriptada.

### AG-06 - Cobrar Reserva

**Descripcion:** Permite cobrar un turno reservado y convertirlo en venta.

**Actores:** Administrador, Recepcionista.

**Precondicion:** Reserva existente, servicio activo y caja abierta si se recibe efectivo.

**Secuencia normal:**

1. El usuario selecciona una reserva en agenda.
2. El usuario presiona Cobrar.
3. El sistema obtiene cliente, servicio, profesional y precio acordado.
4. El sistema prepara el carrito de venta con los datos de la reserva.
5. El usuario registra metodo o metodos de pago.
6. El sistema procesa la venta.
7. El sistema marca la reserva como pagada o completada segun corresponda.
8. El sistema descuenta automaticamente insumos asociados al servicio.
9. El sistema registra movimientos de stock por consumo interno.

**Escenarios alternativos:**

- Si no hay caja abierta y el pago es efectivo, se solicita abrir caja.
- Si falta cliente, servicio o profesional activo, se bloquea el cobro.
- Si un insumo queda con stock negativo, se registra advertencia en auditoria sin bloquear el cobro.

**Postcondicion:** Reserva cobrada, venta registrada e insumos descontados.

---

## 6. Diagramas de caso de uso - Mermaid

Los 8 modulos oficiales de casos de uso son: Agenda, Clientes, Servicios, Productos e Inventario, Ventas, Caja, Profesionales y Usuarios.

### Diagrama general de roles

```mermaid
flowchart LR
  Admin([Administrador])
  Recep([Recepcionista])
  Prof([Profesional])
  Email([Servicio de Email])

  subgraph AMELIA["Sistema AMELIA"]
    AUTH[US-01 Autenticarse]
    REC[US-05 Recuperar contrasena]
    AGENDA[Gestionar agenda y reservas]
    CLIENTES[Gestionar clientes]
    VENTAS[Gestionar ventas, abonos y tickets]
    CAJA[Gestionar caja]
    CATALOGOS[Gestionar servicios, productos e inventario]
    PROFESIONALES[Gestionar profesionales]
    USUARIOS[Administrar usuarios y roles]
    STOCK[Actualizar stock y consumos internos]
  end

  Admin --> AUTH
  Recep --> AUTH
  Prof --> AUTH
  Admin --> REC
  Recep --> REC
  Prof --> REC
  REC --> Email

  Admin --> AGENDA & CLIENTES & VENTAS & CAJA & CATALOGOS & PROFESIONALES & USUARIOS
  Recep --> AGENDA & CLIENTES & VENTAS & CAJA
  Recep -.-> CATALOGOS & PROFESIONALES
  Prof -.-> AGENDA
  Prof -.-> CATALOGOS
  AGENDA --> STOCK
  VENTAS --> STOCK
  VENTAS --> CAJA
```

### Modulo Ventas

```mermaid
flowchart LR
  Admin([Administrador])
  Recep([Recepcionista])
  Prof([Profesional])

  subgraph VT["Modulo Ventas"]
    VT01([VT-01 Realizar Venta])
    VT02([VT-02 Registrar Consumo Interno])
    VT03([VT-03 Registrar Abono])
    VT04([VT-04 Consultar y Anular Ventas])
    VT05([VT-05 Generar Ticket])
    VT06([VT-06 Reimprimir Ticket])
  end

  Admin --> VT01 & VT02 & VT03 & VT04 & VT05 & VT06
  Recep --> VT01 & VT02 & VT03 & VT04 & VT05 & VT06
  Prof -.->|segun permiso| VT02
```

### Modulo Caja

```mermaid
flowchart LR
  Admin([Administrador])
  Recep([Recepcionista])

  subgraph CJ["Modulo Caja"]
    CJ01([CJ-01 Abrir Caja])
    CJ02([CJ-02 Registrar Ingreso o Egreso])
    CJ03([CJ-03 Cerrar y Arquear Caja])
    CJ04([CJ-04 Consultar Historial])
  end

  Admin --> CJ01 & CJ02 & CJ03 & CJ04
  Recep --> CJ01 & CJ02 & CJ03 & CJ04
```

### Modulo Usuarios

```mermaid
flowchart LR
  Any([Cualquier Usuario])
  Admin([Administrador])
  Email([Servicio de Email])

  subgraph US["Modulo Usuarios"]
    US01([US-01 Login])
    US05([US-05 Recuperar Contrasena])
    US02([US-02 Consultar y Buscar Usuarios])
    US03([US-03 Crear Usuario])
    US04([US-04 Editar y Cambiar Estado])
    US06([US-06 Desactivar Usuario])
    US07([US-07 Eliminar Usuario])
  end

  Any --> US01
  Any --> US05
  US05 --> Email
  Admin --> US02 & US03 & US04 & US06 & US07
```

---

## 7. Diagramas de secuencia - Mermaid

### VT-01 - Realizar Venta

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Agrega items, descuento y metodos de pago
    Usuario->>Interfaz: Clic en Cobrar
    Interfaz->>Negocio: ProcesarVenta(venta, detalles, pagos)
    Negocio->>Datos: Revalidar stock, activos y limite de credito
    alt Stock insuficiente o limite excedido
        Negocio-->>Interfaz: Error y bloqueo
    else Venta valida
        Negocio->>Datos: Guardar venta y detalle en transaccion
        loop Por cada producto
            Negocio->>Datos: Descontar stock
        end
        loop Por cada pago
            Negocio->>Datos: Registrar SalePayment
            alt Pago en efectivo
                Negocio->>Datos: Registrar ingreso en caja
            end
        end
        Negocio->>Datos: Actualizar estado PAGADO/PENDIENTE
        Negocio-->>Interfaz: Venta registrada
        Interfaz->>Negocio: Generar ticket PDF
        Interfaz->>Interfaz: Limpiar carrito
    end
```

### VT-04 - Anular Venta

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Selecciona venta y clic en Anular
    Interfaz->>Negocio: AnularVenta(saleId, motivo)
    Negocio->>Datos: Obtener caja abierta
    Negocio->>Datos: Obtener venta y sesion asociada
    alt Sin caja abierta o venta de sesion cerrada
        Negocio-->>Interfaz: Rechazar anulacion
    else Venta pertenece a la sesion actual
        Negocio->>Datos: Cambiar estado a ANULADA
        loop Por cada producto vendido
            Negocio->>Datos: Reponer stock
        end
        alt Existieron pagos en efectivo
            Negocio->>Datos: Registrar egreso de caja
        end
        Negocio->>Datos: Registrar auditoria
        Negocio-->>Interfaz: Anulacion confirmada
    end
```

### CJ-03 - Cerrar y Arquear Caja

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Accede a Cierre de Caja
    Interfaz->>Negocio: ObtenerResumenCajaAbierta(usuario)
    Negocio->>Datos: Consultar sesion y movimientos
    Negocio-->>Interfaz: Desglose por metodo de pago
    Usuario->>Interfaz: Ingresar efectivo contado
    Interfaz->>Negocio: CerrarCaja(efectivoContado)
    Negocio->>Negocio: Calcular efectivo esperado
    Negocio->>Negocio: Calcular diferencia
    Negocio->>Datos: Guardar cierre y movimiento de cierre
    Negocio-->>Interfaz: Caja cerrada con resultado
```

### US-05 - Recuperar Contrasena

```mermaid
sequenceDiagram
    actor Usuario
    participant Login
    participant Negocio
    participant Datos
    participant Email
    Usuario->>Login: Ingresa email para recuperar
    Login->>Negocio: SolicitarRecuperacion(email)
    Negocio->>Datos: Buscar usuario por email
    Negocio->>Negocio: Generar token de 6 digitos
    Negocio->>Datos: Guardar token con vencimiento 15 minutos
    Negocio->>Email: Enviar codigo
    Email-->>Usuario: Codigo recibido
    Usuario->>Login: Ingresa token y nueva contrasena
    Login->>Negocio: RestablecerContrasena(token, nuevaPassword)
    Negocio->>Datos: Validar token vigente
    alt Token invalido o vencido
        Negocio-->>Login: Rechazar operacion
    else Token valido
        Negocio->>Datos: Actualizar hash de contrasena
        Negocio->>Datos: Consumir token
        Negocio-->>Login: Contrasena restablecida
    end
```

### AG-06 - Cobrar Reserva

```mermaid
sequenceDiagram
    actor Usuario
    participant Agenda
    participant Ventas
    participant Negocio
    participant Datos
    Usuario->>Agenda: Selecciona reserva y presiona Cobrar
    Agenda->>Negocio: PrepararCobroReserva(reservaId)
    Negocio->>Datos: Obtener reserva, cliente, servicio y profesional
    Negocio-->>Ventas: Enviar datos al carrito
    Usuario->>Ventas: Registra pagos y confirma
    Ventas->>Negocio: ProcesarVentaDeReserva(reservaId, pagos)
    Negocio->>Datos: Registrar venta y pagos
    Negocio->>Datos: Marcar reserva como pagada
    loop Por cada insumo asociado al servicio
        Negocio->>Datos: Descontar stock por consumo interno
    end
    Negocio-->>Ventas: Cobro confirmado
    Ventas-->>Usuario: Mostrar comprobante
```

---

## 8. Correcciones puntuales para el documento Word

- Reemplazar "caja diaria" por **sesion de caja** cuando se describan apertura, cierre y arqueo.
- Reemplazar "cuenta corriente como metodo de pago" por **saldo pendiente por pago parcial**.
- En anulacion de ventas, aclarar que solo se permite si la venta pertenece a la caja abierta actual.
- En clientes, agregar DNI obligatorio y unico, datos clinicos, consentimiento informado y limite de credito.
- En servicios, agregar duracion valida, precio mayor a cero e insumos asociados.
- En productos, agregar uso interno, venta al publico, vencimiento y movimientos de stock.
- En recuperacion de contrasena, reemplazar flujo asistido por administrador por recuperacion por email con token.
- En agenda, aclarar que el solapamiento se valida por profesional y que los horarios laborales se respetan si estan configurados.

---

## 9. Deuda tecnica / advertencia para defensa

El sistema esta correctamente separado en capas, pero todavia conserva algunas tablas heredadas de pagos que no son el modelo principal actual. El flujo vigente de pagos usa `SalePayments`; las tablas antiguas `Payments` y `PaymentMethods` quedan como compatibilidad historica y no deben presentarse como nucleo funcional del sistema.

La decision simple y mantenible para el TP es documentar el modelo real vigente sin introducir una migracion extra solo por limpieza, porque eso agregaria riesgo innecesario cerca de la entrega.


---

# AMELIA - Roles completos por modulo y caso de uso

Este documento complementa la especificacion de requerimientos. Sirve para reemplazar o ampliar la seccion de actores, roles, matriz de casos de uso y diagramas de caso de uso.

## Criterio usado

En los diagramas de caso de uso se distinguen:

- **Actor principal:** rol humano que inicia o usa el caso de uso.
- **Actor secundario:** componente externo o tecnico que participa para completar la operacion.
- **Alcance restringido:** el rol participa con permisos limitados, por ejemplo solo consulta o agenda propia.

Los roles reales del sistema son:

- **Administrador:** control total.
- **Recepcionista:** operacion diaria: agenda, clientes, ventas, abonos y caja.
- **Profesional:** acceso restringido a su agenda, servicios/productos de consulta y operaciones permitidas.
- **Sistema:** validaciones, calculos, descuentos de stock, auditoria y generacion de comprobantes.
- **Base de Datos:** persistencia de la informacion.
- **Servicio de Email:** envio de token para recuperacion de contrasena.

---

## 1. Permisos por modulo

| Modulo | Administrador | Recepcionista | Profesional | Sistema / Externos |
|---|---|---|---|---|
| Agenda | Control total | Crear, editar, cancelar, bloquear, cobrar y consultar | Consulta de agenda propia | Valida solapamientos, horarios, activos y persistencia |
| Clientes | Control total | Alta, edicion, busqueda e historial | Consulta restringida solo si el negocio lo habilita | Calcula deuda e historial |
| Servicios | Control total | Consulta operativa | Consulta | Valida reglas e insumos asociados |
| Productos e Inventario | Control total | Consulta y operaciones autorizadas | Consulta / consumo interno segun permiso | Registra movimientos y alerta stock |
| Ventas | Control total | Venta, abonos, anulacion con motivo y tickets | Consumo interno segun permiso | Valida stock, credito, pagos, caja y tickets |
| Caja | Control total | Apertura, movimientos, cierre e historial operativo | Sin acceso | Calcula arqueo, diferencias y movimientos |
| Profesionales | Control total | Consulta y agenda operativa | Consulta de agenda propia | Valida horarios y asociaciones |
| Usuarios | Control total | Sin acceso administrativo | Sin acceso administrativo | Hash, permisos, token y auditoria |

**Nota:** los diagramas de caso de uso se organizan en 8 modulos: Agenda, Clientes, Servicios, Productos e Inventario, Ventas, Caja, Profesionales y Usuarios. Reportes y auditoria quedan documentados como funciones transversales del sistema, no como modulo independiente de caso de uso.

---

## 2. Matriz completa de casos de uso

| Codigo | Caso de uso | Administrador | Recepcionista | Profesional | Sistema / Externos |
|---|---|---:|---:|---:|---|
| AG-01 | Visualizar Agenda Semanal | Si | Si | Solo agenda propia | Sistema + BD |
| AG-02 | Crear Nueva Reserva | Si | Si | No | Sistema + BD |
| AG-03 | Editar Reserva Existente | Si | Si | No | Sistema + BD |
| AG-04 | Cancelar Reserva | Si | Si | No | Sistema + BD |
| AG-05 | Crear Bloqueo Horario | Si | Si | No | Sistema + BD |
| AG-06 | Cobrar Reserva | Si | Si | No | Sistema + BD |
| CL-01 | Consultar y Buscar Clientes | Si | Si | Restringido si aplica | Sistema + BD |
| CL-02 | Crear Nuevo Cliente | Si | Si | No | Sistema + BD |
| CL-03 | Editar Cliente Existente | Si | Si | No | Sistema + BD |
| CL-04 | Desactivar Cliente | Si | No | No | Sistema + BD |
| CL-05 | Eliminar Cliente | Si | No | No | Sistema + BD |
| CL-06 | Ver Historial de Cliente | Si | Si | Restringido si aplica | Sistema + BD |
| SV-01 | Consultar y Buscar Servicios | Si | Si | Si | Sistema + BD |
| SV-02 | Crear Nuevo Servicio | Si | No | No | Sistema + BD |
| SV-03 | Editar Servicio Existente | Si | No | No | Sistema + BD |
| SV-04 | Desactivar Servicio | Si | No | No | Sistema + BD |
| SV-05 | Eliminar Servicio | Si | No | No | Sistema + BD |
| SV-06 | Gestionar Categorias de Servicios | Si | No | No | Sistema + BD |
| PD-01 | Consultar y Buscar Productos | Si | Si | Si, consulta | Sistema + BD |
| PD-02 | Crear Nuevo Producto | Si | No | No | Sistema + BD |
| PD-03 | Editar Producto Existente | Si | No | No | Sistema + BD |
| PD-04 | Desactivar Producto | Si | No | No | Sistema + BD |
| PD-05 | Eliminar Producto | Si | No | No | Sistema + BD |
| PD-06 | Gestionar Marcas, Categorias y Formatos | Si | No | No | Sistema + BD |
| VT-01 | Realizar Venta | Si | Si | No | Sistema + BD |
| VT-02 | Registrar Consumo Interno | Si | Si | Segun permiso | Sistema + BD |
| VT-03 | Registrar Abono | Si | Si | No | Sistema + BD |
| VT-04 | Consultar y Anular Ventas Facturadas | Si | Si, con motivo para anular | No | Sistema + BD |
| VT-05 | Generar Ticket | Si | Si | No | Sistema + BD |
| VT-06 | Reimprimir Ticket | Si | Si | No | Sistema + BD |
| CJ-01 | Abrir Caja | Si | Si | No | Sistema + BD |
| CJ-02 | Registrar Ingreso o Egreso | Si | Si | No | Sistema + BD |
| CJ-03 | Cerrar y Arquear Caja | Si | Si | No | Sistema + BD |
| CJ-04 | Consultar Historial de Caja | Si | Si, operativo | No | Sistema + BD |
| PF-01 | Consultar y Buscar Profesionales | Si | Si | Consulta propia/restringida | Sistema + BD |
| PF-02 | Crear Nuevo Profesional | Si | No | No | Sistema + BD |
| PF-03 | Editar Profesional | Si | No | No | Sistema + BD |
| PF-04 | Consultar Agenda Individual | Si | Si | Agenda propia | Sistema + BD |
| PF-05 | Desactivar Profesional | Si | No | No | Sistema + BD |
| PF-06 | Eliminar Profesional | Si | No | No | Sistema + BD |
| US-01 | Autenticacion de Usuario | Si | Si | Si | Sistema + BD |
| US-02 | Consultar y Buscar Usuarios | Si | No | No | Sistema + BD |
| US-03 | Crear Nuevo Usuario | Si | No | No | Sistema + BD |
| US-04 | Editar y Cambiar Estado | Si | No | No | Sistema + BD |
| US-05 | Recuperar y Restablecer Contrasena | Si | Si | Si | Sistema + BD + Email |
| US-06 | Desactivar Usuario | Si | No | No | Sistema + BD |
| US-07 | Eliminar Usuario | Si | No | No | Sistema + BD |

---

## 3. Texto para pegar en la especificacion

### Actores humanos

**Administrador:** usuario con control total del sistema. Puede administrar usuarios, roles, clientes, profesionales, servicios, productos, ventas, caja, reportes y auditoria. Tambien ejecuta operaciones criticas como eliminaciones, cambios de estado, anulaciones y configuracion de catalogos.

**Recepcionista:** usuario operativo. Puede administrar la agenda diaria, registrar clientes, cobrar reservas, realizar ventas, registrar abonos, abrir y cerrar caja, consultar historial operativo y anular ventas dentro de la caja abierta cuando ingresa motivo obligatorio.

**Profesional:** usuario de acceso restringido. Puede consultar su agenda individual y acceder a informacion operativa permitida, como servicios o productos de consulta. No administra caja, usuarios ni configuraciones sensibles.

### Actores secundarios

**Sistema:** ejecuta validaciones y reglas de negocio. Controla disponibilidad de agenda, stock, limite de credito, caja abierta, permisos, estados activos, calculo de deuda, arqueo de caja, auditoria y generacion de comprobantes.

**Base de Datos:** almacena usuarios, roles, clientes, profesionales, servicios, productos, reservas, ventas, pagos, caja, movimientos de stock, reportes y auditoria.

**Servicio de Email:** participa en la recuperacion de contrasena enviando el codigo numerico de restablecimiento.

---

## 4. Observacion para defensa

No todos los roles deben aparecer conectados a todos los casos de uso. Mostrar a un rol en un caso donde no tiene permiso genera una especificacion incorrecta. Lo correcto es mostrar:

- Administrador en casi todos los casos por control total.
- Recepcionista en operaciones diarias.
- Profesional solo en consulta propia o acciones restringidas.
- Sistema, Base de Datos y Email cuando participan como actores secundarios.

Esto evita sobre-documentar permisos que el sistema no tiene y mantiene coherencia con seguridad, SOLID y separacion de responsabilidades.


---

# Diagramas completos de casos de uso por modulo
## cu-general-roles

```mermaid
flowchart LR
  Admin([Administrador])
  Recep([Recepcionista])
  Prof([Profesional])
  Email([Servicio de Email])

  subgraph AMELIA["Sistema AMELIA"]
    AUTH[US-01 Autenticarse]
    REC[US-05 Recuperar contrasena]
    AGENDA[Gestionar agenda y reservas]
    CLIENTES[Gestionar clientes]
    VENTAS[Gestionar ventas, abonos y tickets]
    CAJA[Gestionar caja]
    CATALOGOS[Gestionar servicios, productos e inventario]
    PROFESIONALES[Gestionar profesionales]
    USUARIOS[Administrar usuarios y roles]
    STOCK[Actualizar stock y consumos internos]
  end

  Admin --> AUTH
  Recep --> AUTH
  Prof --> AUTH
  Admin --> REC
  Recep --> REC
  Prof --> REC
  REC --> Email

  Admin --> AGENDA & CLIENTES & VENTAS & CAJA & CATALOGOS & PROFESIONALES & USUARIOS
  Recep --> AGENDA & CLIENTES & VENTAS & CAJA
  Recep -.-> CATALOGOS & PROFESIONALES
  Prof -.-> AGENDA
  Prof -.-> CATALOGOS
  AGENDA --> STOCK
  VENTAS --> STOCK
  VENTAS --> CAJA
```

## cu-agenda-completo

```mermaid
flowchart LR
  Admin([Administrador])
  Recep([Recepcionista])
  Prof([Profesional])
  Sistema([Sistema])
  BD[(Base de Datos)]

  subgraph AG["Modulo Agenda"]
    AG01([AG-01 Visualizar Agenda Semanal])
    AG02([AG-02 Crear Nueva Reserva])
    AG03([AG-03 Editar Reserva])
    AG04([AG-04 Cancelar Reserva])
    AG05([AG-05 Crear Bloqueo Horario])
    AG06([AG-06 Cobrar Reserva])
  end

  Admin --> AG01 & AG02 & AG03 & AG04 & AG05 & AG06
  Recep --> AG01 & AG02 & AG03 & AG04 & AG05 & AG06
  Prof -.->|agenda propia| AG01
  Sistema -.->|valida horarios y solapamientos| AG02 & AG03 & AG05
  Sistema -.->|prepara cobro y descuenta insumos| AG06
  AG01 & AG02 & AG03 & AG04 & AG05 & AG06 -.-> BD
```

## cu-clientes-completo

```mermaid
flowchart LR
  Admin([Administrador])
  Recep([Recepcionista])
  Prof([Profesional])
  Sistema([Sistema])
  BD[(Base de Datos)]

  subgraph CL["Modulo Clientes"]
    CL01([CL-01 Consultar y Buscar Clientes])
    CL02([CL-02 Crear Nuevo Cliente])
    CL03([CL-03 Editar Cliente])
    CL04([CL-04 Desactivar Cliente])
    CL05([CL-05 Eliminar Cliente])
    CL06([CL-06 Ver Historial])
  end

  Admin --> CL01 & CL02 & CL03 & CL04 & CL05 & CL06
  Recep --> CL01 & CL02 & CL03 & CL06
  Prof -.->|consulta restringida si aplica| CL01 & CL06
  Sistema -.->|valida DNI, duplicados y deuda| CL02 & CL03 & CL06
  CL01 & CL02 & CL03 & CL04 & CL05 & CL06 -.-> BD
```

## cu-servicios-completo

```mermaid
flowchart LR
  Admin([Administrador])
  Recep([Recepcionista])
  Prof([Profesional])
  Sistema([Sistema])
  BD[(Base de Datos)]

  subgraph SV["Modulo Servicios"]
    SV01([SV-01 Consultar y Buscar Servicios])
    SV02([SV-02 Crear Nuevo Servicio])
    SV03([SV-03 Editar Servicio])
    SV04([SV-04 Desactivar Servicio])
    SV05([SV-05 Eliminar Servicio])
    SV06([SV-06 Gestionar Categorias])
  end

  Admin --> SV01 & SV02 & SV03 & SV04 & SV05 & SV06
  Recep -.->|consulta operativa| SV01
  Prof -.->|consulta| SV01
  Sistema -.->|valida precio, duracion, categoria e insumos| SV02 & SV03
  SV01 & SV02 & SV03 & SV04 & SV05 & SV06 -.-> BD
```

## cu-productos-completo

```mermaid
flowchart LR
  Admin([Administrador])
  Recep([Recepcionista])
  Prof([Profesional])
  Sistema([Sistema])
  BD[(Base de Datos)]

  subgraph PD["Modulo Productos e Inventario"]
    PD01([PD-01 Consultar y Buscar Productos])
    PD02([PD-02 Crear Nuevo Producto])
    PD03([PD-03 Editar Producto])
    PD04([PD-04 Desactivar Producto])
    PD05([PD-05 Eliminar Producto])
    PD06([PD-06 Gestionar Marcas, Categorias y Formatos])
  end

  Admin --> PD01 & PD02 & PD03 & PD04 & PD05 & PD06
  Recep -.->|consulta y operaciones permitidas| PD01
  Prof -.->|consulta / consumo interno segun permiso| PD01
  Sistema -.->|registra movimientos de stock| PD02 & PD03
  PD01 & PD02 & PD03 & PD04 & PD05 & PD06 -.-> BD
```

## cu-ventas-completo

```mermaid
flowchart LR
  Admin([Administrador])
  Recep([Recepcionista])
  Prof([Profesional])
  Sistema([Sistema])
  BD[(Base de Datos)]

  subgraph VT["Modulo Ventas"]
    VT01([VT-01 Realizar Venta])
    VT02([VT-02 Registrar Consumo Interno])
    VT03([VT-03 Registrar Abono])
    VT04([VT-04 Consultar y Anular Ventas])
    VT05([VT-05 Generar Ticket])
    VT06([VT-06 Reimprimir Ticket])
  end

  Admin --> VT01 & VT02 & VT03 & VT04 & VT05 & VT06
  Recep --> VT01 & VT02 & VT03 & VT04 & VT05 & VT06
  Prof -.->|consumo interno segun permiso| VT02
  Sistema -.->|valida stock, credito, caja y pagos| VT01 & VT03 & VT04
  Sistema -.->|genera comprobantes| VT05 & VT06
  VT01 & VT02 & VT03 & VT04 & VT05 & VT06 -.-> BD
```

## cu-caja-completo

```mermaid
flowchart LR
  Admin([Administrador])
  Recep([Recepcionista])
  Sistema([Sistema])
  BD[(Base de Datos)]

  subgraph CJ["Modulo Caja"]
    CJ01([CJ-01 Abrir Caja])
    CJ02([CJ-02 Registrar Ingreso o Egreso])
    CJ03([CJ-03 Cerrar y Arquear Caja])
    CJ04([CJ-04 Consultar Historial])
  end

  Admin --> CJ01 & CJ02 & CJ03 & CJ04
  Recep --> CJ01 & CJ02 & CJ03 & CJ04
  Sistema -.->|controla caja abierta y calcula arqueo| CJ01 & CJ02 & CJ03
  CJ01 & CJ02 & CJ03 & CJ04 -.-> BD
```

## cu-profesionales-completo

```mermaid
flowchart LR
  Admin([Administrador])
  Recep([Recepcionista])
  Prof([Profesional])
  Sistema([Sistema])
  BD[(Base de Datos)]

  subgraph PF["Modulo Profesionales"]
    PF01([PF-01 Consultar y Buscar Profesionales])
    PF02([PF-02 Crear Nuevo Profesional])
    PF03([PF-03 Editar Profesional])
    PF04([PF-04 Consultar Agenda Individual])
    PF05([PF-05 Desactivar Profesional])
    PF06([PF-06 Eliminar Profesional])
  end

  Admin --> PF01 & PF02 & PF03 & PF04 & PF05 & PF06
  Recep --> PF01 & PF04
  Prof -.->|agenda propia| PF04
  Sistema -.->|valida DNI, horarios y asociaciones| PF02 & PF03 & PF04
  PF01 & PF02 & PF03 & PF04 & PF05 & PF06 -.-> BD
```

## cu-usuarios-completo

```mermaid
flowchart LR
  Any([Cualquier Usuario])
  Admin([Administrador])
  Recep([Recepcionista])
  Prof([Profesional])
  Sistema([Sistema])
  Email([Servicio de Email])
  BD[(Base de Datos)]

  subgraph US["Modulo Usuarios"]
    US01([US-01 Autenticacion])
    US02([US-02 Consultar y Buscar Usuarios])
    US03([US-03 Crear Nuevo Usuario])
    US04([US-04 Editar y Cambiar Estado])
    US05([US-05 Recuperar y Restablecer Contrasena])
    US06([US-06 Desactivar Usuario])
    US07([US-07 Eliminar Usuario])
  end

  Any --> US01
  Admin --> US01 & US02 & US03 & US04 & US05 & US06 & US07
  Recep --> US01 & US05
  Prof --> US01 & US05
  Sistema -.->|hash, permisos, token y reglas de seguridad| US01 & US03 & US04 & US05
  US05 -.-> Email
  US01 & US02 & US03 & US04 & US05 & US06 & US07 -.-> BD
```

---

# Diagramas de secuencia completos
# Diagramas de secuencia - Interfaz / Negocio / Datos

Fuente: especificacion de requerimientos del sistema AMELIA.

## AG-01 - Visualizar Agenda Semanal

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Accede al modulo Agenda
    Interfaz->>Negocio: ObtenerAgendaSemanal(fecha, usuario)
    Negocio->>Datos: Consultar profesionales activos
    Negocio->>Datos: Consultar reservas y bloqueos de la semana
    alt Sin conexion a datos
        Negocio-->>Interfaz: Error de conexion + agenda vacia
    else Consulta correcta
        Negocio-->>Interfaz: Matriz semanal
        Interfaz->>Interfaz: Renderizar grilla por profesional y horario
    end
    Usuario->>Interfaz: Semana anterior/siguiente
    Interfaz->>Negocio: ObtenerAgendaSemanal(nuevoRango, usuario)
```

## AG-02 - Crear Nueva Reserva

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Clic en Nuevo Turno o celda vacia
    Interfaz->>Negocio: ObtenerDatosFormularioReserva()
    Negocio->>Datos: Consultar clientes, servicios y profesionales activos
    Negocio-->>Interfaz: Datos para seleccion
    Usuario->>Interfaz: Selecciona cliente, servicio, fecha, hora y profesional
    Interfaz->>Negocio: CrearReserva(datos)
    Negocio->>Datos: Validar activos y horario laboral
    Negocio->>Datos: Verificar solapamiento del profesional
    alt Horario ocupado o datos invalidos
        Negocio-->>Interfaz: Advertencia y bloqueo del guardado
    else Reserva valida
        Negocio->>Datos: Insertar reserva pendiente
        Negocio-->>Interfaz: Reserva creada
        Interfaz->>Interfaz: Actualizar matriz visual
    end
```

## AG-03 - Editar Reserva Existente

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Selecciona turno pendiente
    Interfaz->>Negocio: ObtenerDetalleReserva(reservaId)
    Negocio->>Datos: Buscar reserva actual
    Negocio-->>Interfaz: Datos del turno
    Usuario->>Interfaz: Edita fecha, hora, servicio o profesional
    Interfaz->>Negocio: ActualizarReserva(reservaId, cambios)
    Negocio->>Datos: Validar disponibilidad nueva
    alt Nuevo horario ocupado
        Negocio-->>Interfaz: Alerta de conflicto
    else Cambios validos
        Negocio->>Datos: Actualizar reserva
        Negocio-->>Interfaz: Reserva actualizada
        Interfaz->>Interfaz: Refrescar agenda
    end
```

## AG-04 - Cancelar Reserva

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Selecciona turno pendiente
    Usuario->>Interfaz: Clic en Cancelar Turno
    Interfaz->>Interfaz: Solicitar confirmacion
    alt Usuario no confirma
        Interfaz-->>Usuario: Cierre sin cambios
    else Usuario confirma
        Interfaz->>Negocio: CancelarReserva(reservaId)
        Negocio->>Datos: Cambiar estado a Cancelado
        Negocio-->>Interfaz: Cancelacion registrada
        Interfaz->>Interfaz: Liberar celda en grilla
    end
```

## AG-05 - Crear Bloqueo Horario

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Selecciona Anadir Bloqueo
    Interfaz->>Negocio: ObtenerProfesionalesActivos()
    Negocio->>Datos: Consultar profesionales
    Negocio-->>Interfaz: Lista de profesionales
    Usuario->>Interfaz: Ingresa titulo, fecha, hora y profesional
    Interfaz->>Negocio: CrearBloqueo(datos)
    Negocio->>Datos: Verificar franja libre
    alt Existe turno o bloqueo
        Negocio-->>Interfaz: Conflicto de horario
    else Franja libre
        Negocio->>Datos: Insertar bloqueo horario
        Negocio-->>Interfaz: Bloqueo creado
        Interfaz->>Interfaz: Pintar celdas bloqueadas
    end
```

## AG-06 - Cobrar Reserva

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Selecciona turno finalizado y clic en Cobrar
    Interfaz->>Negocio: PrepararCobroReserva(reservaId)
    Negocio->>Datos: Obtener reserva, cliente, servicio y caja abierta
    alt Caja cerrada
        Negocio-->>Interfaz: Solicitar apertura de caja
    else Caja abierta
        Negocio-->>Interfaz: Datos para carrito
        Interfaz->>Negocio: ProcesarVentaDeReserva(reservaId, pagos)
        Negocio->>Datos: Registrar venta y pagos
        Negocio->>Datos: Marcar reserva como Pagada
        Negocio->>Datos: Descontar insumos asociados al servicio
        Negocio-->>Interfaz: Cobro confirmado
    end
```

## CL-01 - Consultar y Buscar Clientes

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Accede a Clientes
    Interfaz->>Negocio: ListarClientes()
    Negocio->>Datos: Consultar clientes
    Negocio-->>Interfaz: Lista paginada
    Usuario->>Interfaz: Ingresa criterio de busqueda
    Interfaz->>Negocio: BuscarClientes(criterio)
    Negocio->>Datos: Filtrar por nombre, DNI o telefono
    alt Sin resultados
        Negocio-->>Interfaz: Lista vacia
    else Coincidencias
        Negocio-->>Interfaz: Clientes encontrados
    end
```

## CL-02 - Crear Nuevo Cliente

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Clic en Nuevo Cliente
    Interfaz->>Interfaz: Mostrar formulario
    Usuario->>Interfaz: Carga datos personales
    Interfaz->>Negocio: CrearCliente(cliente)
    Negocio->>Datos: Validar duplicados y datos obligatorios
    alt Datos duplicados o incompletos
        Negocio-->>Interfaz: Mensaje de validacion
    else Cliente valido
        Negocio->>Datos: Insertar cliente
        Negocio-->>Interfaz: Cliente creado
        Interfaz->>Interfaz: Cerrar formulario y refrescar lista
    end
```

## CL-03 - Editar Cliente Existente

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Selecciona cliente y clic en Editar
    Interfaz->>Negocio: ObtenerCliente(clienteId)
    Negocio->>Datos: Buscar cliente
    Negocio-->>Interfaz: Datos actuales
    Usuario->>Interfaz: Modifica campos y guarda
    Interfaz->>Negocio: ActualizarCliente(cliente)
    Negocio->>Datos: Revalidar restricciones
    alt Conflicto de datos
        Negocio-->>Interfaz: Advertencia
    else Cambios validos
        Negocio->>Datos: Actualizar registro
        Negocio-->>Interfaz: Cliente actualizado
    end
```

## CL-04 - Desactivar Cliente

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Selecciona cliente y cambia estado
    Interfaz->>Interfaz: Mostrar advertencia
    alt Usuario cancela
        Interfaz-->>Usuario: Sin cambios
    else Usuario confirma
        Interfaz->>Negocio: CambiarEstadoCliente(clienteId)
        Negocio->>Datos: Actualizar IsActive
        Negocio-->>Interfaz: Estado actualizado
        Interfaz->>Interfaz: Refrescar grilla
    end
```

## CL-05 - Eliminar Cliente

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Selecciona cliente y clic en Eliminar
    Interfaz->>Negocio: PuedeEliminarCliente(clienteId)
    Negocio->>Datos: Verificar turnos, ventas y saldos asociados
    alt Tiene dependencias
        Negocio-->>Interfaz: Rechazar y sugerir baja logica
    else Sin dependencias
        Negocio-->>Interfaz: Solicitar confirmacion final
        Usuario->>Interfaz: Confirma eliminacion
        Interfaz->>Negocio: EliminarCliente(clienteId)
        Negocio->>Datos: DELETE cliente
        Negocio-->>Interfaz: Cliente eliminado
    end
```

## CL-06 - Ver Historial

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Selecciona cliente y clic en Ver Historial
    Interfaz->>Negocio: ObtenerHistorialCliente(clienteId)
    par Turnos
        Negocio->>Datos: Consultar turnos asistidos
    and Servicios
        Negocio->>Datos: Consultar servicios consumidos
    and Cuenta
        Negocio->>Datos: Consultar saldo y movimientos
    end
    alt Cliente sin historial
        Negocio-->>Interfaz: Tablas vacias
    else Historial disponible
        Negocio-->>Interfaz: Ficha completa
    end
```

## SV-01 - Consultar y Buscar Servicios

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Accede a Servicios
    Interfaz->>Negocio: ListarServicios()
    Negocio->>Datos: Consultar catalogo por categoria
    Negocio-->>Interfaz: Servicios disponibles
    Usuario->>Interfaz: Filtra por texto o categoria
    Interfaz->>Negocio: BuscarServicios(criterio)
    Negocio->>Datos: Consultar coincidencias
    alt Sin resultados
        Negocio-->>Interfaz: Catalogo vacio
    else Coincidencias
        Negocio-->>Interfaz: Lista filtrada
    end
```

## SV-02 - Crear Nuevo Servicio

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Clic en Nuevo Servicio
    Interfaz->>Negocio: ObtenerCategoriasServicio()
    Negocio->>Datos: Consultar categorias
    Negocio-->>Interfaz: Categorias disponibles
    Usuario->>Interfaz: Carga nombre, precio, duracion y categoria
    Interfaz->>Negocio: CrearServicio(servicio)
    Negocio->>Datos: Validar nombre unico en categoria
    alt Nombre duplicado o datos invalidos
        Negocio-->>Interfaz: Advertencia
    else Servicio valido
        Negocio->>Datos: Insertar servicio
        Negocio-->>Interfaz: Servicio creado
    end
```

## SV-03 - Editar Servicio Existente

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Selecciona servicio y clic en Editar
    Interfaz->>Negocio: ObtenerServicio(servicioId)
    Negocio->>Datos: Buscar servicio
    Negocio-->>Interfaz: Datos actuales
    Usuario->>Interfaz: Modifica datos y guarda
    Interfaz->>Negocio: ActualizarServicio(servicio)
    Negocio->>Datos: Validar reglas de negocio
    alt Error de validacion
        Negocio-->>Interfaz: Mensaje de error
    else Actualizacion valida
        Negocio->>Datos: Actualizar servicio
        Negocio-->>Interfaz: Servicio actualizado
    end
```

## SV-04 - Desactivar Servicio

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Selecciona servicio y cambia estado
    Interfaz->>Interfaz: Advertir impacto en nuevos turnos
    Usuario->>Interfaz: Confirma accion
    Interfaz->>Negocio: CambiarEstadoServicio(servicioId)
    Negocio->>Datos: Actualizar IsActive
    Negocio-->>Interfaz: Estado actualizado
    Interfaz->>Interfaz: Refrescar catalogo
```

## SV-05 - Eliminar Servicio

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Selecciona servicio y clic en Eliminar
    Interfaz->>Negocio: PuedeEliminarServicio(servicioId)
    Negocio->>Datos: Verificar turnos o ventas vinculadas
    alt Tiene historial
        Negocio-->>Interfaz: Rechazar y sugerir baja logica
    else Sin historial
        Negocio-->>Interfaz: Pedir confirmacion
        Usuario->>Interfaz: Confirma eliminacion
        Interfaz->>Negocio: EliminarServicio(servicioId)
        Negocio->>Datos: DELETE servicio
        Negocio-->>Interfaz: Servicio eliminado
    end
```

## SV-06 - Gestionar Categorias

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Accede a Categorias de Servicios
    Interfaz->>Negocio: ListarCategorias()
    Negocio->>Datos: Consultar categorias
    Negocio-->>Interfaz: Lista actual
    Usuario->>Interfaz: Crea o elimina categoria
    Interfaz->>Negocio: GuardarCambioCategoria(accion, datos)
    alt Crear categoria
        Negocio->>Datos: Validar nombre unico
        Negocio->>Datos: Insertar categoria
    else Eliminar categoria
        Negocio->>Datos: Verificar servicios vinculados
        Negocio->>Datos: Eliminar si no tiene dependencias
    end
    Negocio-->>Interfaz: Resultado de operacion
```

## PD-01 - Consultar y Buscar Productos

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Accede a Productos
    Interfaz->>Negocio: ListarProductos()
    Negocio->>Datos: Consultar inventario
    Negocio-->>Interfaz: Productos con stock
    Usuario->>Interfaz: Busca por nombre, codigo o marca
    Interfaz->>Negocio: BuscarProductos(criterio)
    Negocio->>Datos: Consultar coincidencias
    Negocio-->>Interfaz: Lista filtrada
    Interfaz->>Interfaz: Resaltar stock bajo o vencimiento
```

## PD-02 - Crear Nuevo Producto

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Clic en Nuevo Producto
    Interfaz->>Negocio: ObtenerAuxiliaresProducto()
    Negocio->>Datos: Consultar marcas, formatos y categorias
    Negocio-->>Interfaz: Datos auxiliares
    Usuario->>Interfaz: Carga producto y stock inicial
    Interfaz->>Negocio: CrearProducto(producto)
    Negocio->>Datos: Validar codigo unico
    alt Codigo duplicado o datos invalidos
        Negocio-->>Interfaz: Advertencia
    else Producto valido
        Negocio->>Datos: Insertar producto
        Negocio->>Datos: Registrar movimiento de stock inicial
        Negocio-->>Interfaz: Producto creado
    end
```

## PD-03 - Editar Producto Existente

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Selecciona producto y clic en Editar
    Interfaz->>Negocio: ObtenerProducto(productoId)
    Negocio->>Datos: Buscar producto
    Negocio-->>Interfaz: Datos actuales
    Usuario->>Interfaz: Modifica datos o stock
    Interfaz->>Negocio: ActualizarProducto(producto)
    Negocio->>Datos: Validar reglas y codigo
    alt Ajuste de stock
        Negocio->>Datos: Registrar movimiento de ajuste
    end
    Negocio->>Datos: Actualizar producto
    Negocio-->>Interfaz: Producto actualizado
```

## PD-04 - Desactivar Producto

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Selecciona producto y cambia estado
    Interfaz->>Interfaz: Advertir que no se vendera ni usara
    Usuario->>Interfaz: Confirma accion
    Interfaz->>Negocio: CambiarEstadoProducto(productoId)
    Negocio->>Datos: Actualizar IsActive
    Negocio-->>Interfaz: Estado actualizado
    Interfaz->>Interfaz: Refrescar inventario
```

## PD-05 - Eliminar Producto

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Selecciona producto y clic en Eliminar
    Interfaz->>Negocio: PuedeEliminarProducto(productoId)
    Negocio->>Datos: Verificar ventas, stock y movimientos
    alt Tiene historial o stock
        Negocio-->>Interfaz: Rechazar eliminacion
    else Sin dependencias
        Negocio-->>Interfaz: Pedir confirmacion
        Usuario->>Interfaz: Confirma eliminacion
        Interfaz->>Negocio: EliminarProducto(productoId)
        Negocio->>Datos: DELETE producto
        Negocio-->>Interfaz: Producto eliminado
    end
```

## PD-06 - Gestionar Auxiliares

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Accede a marcas/categorias/formatos
    Interfaz->>Negocio: ListarAuxiliares(tipo)
    Negocio->>Datos: Consultar auxiliares
    Negocio-->>Interfaz: Lista actual
    Usuario->>Interfaz: Crea, edita o elimina auxiliar
    Interfaz->>Negocio: GuardarAuxiliar(accion, tipo, datos)
    Negocio->>Datos: Validar duplicados y dependencias
    alt Tiene productos vinculados al eliminar
        Negocio-->>Interfaz: Rechazar borrado
    else Operacion valida
        Negocio->>Datos: Persistir cambio
        Negocio-->>Interfaz: Auxiliar actualizado
    end
```

## VT-01 - Realizar Venta

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Carga cliente, items, descuento y pagos
    Usuario->>Interfaz: Clic en Cobrar
    Interfaz->>Negocio: ProcesarVenta(venta, detalles, pagos)
    Negocio->>Datos: Validar caja, cliente, items, stock y credito
    alt Validacion fallida
        Negocio-->>Interfaz: Error y bloqueo de venta
    else Validacion correcta
        Negocio->>Datos: Guardar venta y detalle en transaccion
        loop Por cada producto
            Negocio->>Datos: Descontar stock
        end
        loop Por cada pago
            Negocio->>Datos: Registrar pago
            alt Pago en efectivo
                Negocio->>Datos: Registrar ingreso en caja
            end
        end
        Negocio-->>Interfaz: Venta registrada
        Interfaz->>Negocio: Generar ticket PDF
    end
```

## VT-02 - Registrar Consumo Interno

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Selecciona consumo interno
    Interfaz->>Negocio: ObtenerProductosUsoInterno()
    Negocio->>Datos: Consultar productos disponibles
    Negocio-->>Interfaz: Productos para consumo
    Usuario->>Interfaz: Indica producto, cantidad y motivo
    Interfaz->>Negocio: RegistrarConsumoInterno(datos)
    Negocio->>Datos: Validar stock disponible
    alt Stock insuficiente
        Negocio-->>Interfaz: Bloquear consumo
    else Stock suficiente
        Negocio->>Datos: Descontar stock
        Negocio->>Datos: Registrar movimiento de consumo interno
        Negocio-->>Interfaz: Consumo registrado
    end
```

## VT-03 - Registrar Abono

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Busca cliente con deuda
    Interfaz->>Negocio: ObtenerDeudaCliente(clienteId)
    Negocio->>Datos: Consultar ventas pendientes y saldo
    Negocio-->>Interfaz: Deuda total
    Usuario->>Interfaz: Ingresa monto y metodo de pago
    Interfaz->>Negocio: RegistrarAbono(clienteId, monto, metodo)
    Negocio->>Datos: Validar caja abierta si corresponde
    alt Monto excede deuda
        Negocio-->>Interfaz: Rechazar abono
    else Abono valido
        Negocio->>Datos: Registrar pago y movimiento de saldo
        Negocio->>Datos: Registrar ingreso en caja si aplica
        Negocio-->>Interfaz: Abono registrado
    end
```

## VT-04 - Consultar Ventas Facturadas

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Ingresa a Historial de Ventas
    Interfaz->>Negocio: ListarVentas(filtros)
    Negocio->>Datos: Consultar ventas ordenadas por fecha
    Negocio-->>Interfaz: Ventas facturadas
    Usuario->>Interfaz: Selecciona venta y clic en Anular
    Interfaz->>Negocio: AnularVenta(ventaId, motivo)
    Negocio->>Datos: Verificar caja abierta y sesion de la venta
    alt Venta no anulable
        Negocio-->>Interfaz: Rechazar anulacion
    else Venta anulable
        Negocio->>Datos: Marcar venta anulada
        Negocio->>Datos: Reponer stock y registrar egreso
        Negocio->>Datos: Auditar operacion
        Negocio-->>Interfaz: Venta anulada
    end
```

## VT-05 - Generar Ticket

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Confirma venta o abono
    Interfaz->>Negocio: GenerarTicket(operacionId)
    Negocio->>Datos: Obtener datos inmutables del comprobante
    alt Error al generar PDF
        Negocio-->>Interfaz: Notificar error sin revertir venta
    else PDF generado
        Negocio-->>Interfaz: Archivo de ticket
        Interfaz->>Interfaz: Mostrar o guardar comprobante
    end
```

## VT-06 - Reimprimir Ticket

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Selecciona venta y clic en Reimprimir
    Interfaz->>Negocio: ReimprimirTicket(ventaId)
    Negocio->>Datos: Consultar venta y detalle
    alt Venta anulada
        Negocio-->>Interfaz: Rechazar o generar con marca ANULADO
    else Venta valida
        Negocio-->>Interfaz: PDF regenerado
        Interfaz->>Interfaz: Presentar comprobante
    end
```

## CJ-01 - Abrir Caja

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Intenta acceder a funcion financiera
    Interfaz->>Negocio: VerificarCajaAbierta(usuario)
    Negocio->>Datos: Consultar sesiones abiertas
    alt Caja ya abierta
        Negocio-->>Interfaz: Acceso permitido
    else Caja cerrada
        Negocio-->>Interfaz: Solicitar fondo inicial
        Usuario->>Interfaz: Ingresa monto y abre caja
        Interfaz->>Negocio: AbrirCaja(usuario, fondo)
        Negocio->>Datos: Registrar sesion y movimiento de apertura
        Negocio-->>Interfaz: Caja abierta
    end
```

## CJ-02 - Registrar Ingreso / Egreso

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Selecciona Nuevo Movimiento
    Interfaz->>Negocio: VerificarCajaAbierta()
    Negocio->>Datos: Consultar sesion actual
    alt No hay caja abierta
        Negocio-->>Interfaz: Bloquear operacion
    else Caja abierta
        Usuario->>Interfaz: Ingresa tipo, monto, categoria y descripcion
        Interfaz->>Negocio: RegistrarMovimiento(datos)
        Negocio->>Datos: Guardar ingreso/egreso
        Negocio-->>Interfaz: Movimiento registrado
        Interfaz->>Interfaz: Actualizar saldo parcial
    end
```

## CJ-03 - Cerrar y Arquear Caja

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Accede a Cierre de Caja
    Interfaz->>Negocio: ObtenerResumenCaja(sessionId)
    Negocio->>Datos: Consultar movimientos de la sesion
    Negocio-->>Interfaz: Desglose sin revelar efectivo esperado
    Usuario->>Interfaz: Declara efectivo fisico contado
    Interfaz->>Negocio: CerrarCaja(sessionId, efectivoReal)
    Negocio->>Datos: Recalcular ingresos y egresos
    Negocio->>Negocio: Comparar efectivo real vs esperado
    alt Diferencia distinta de cero
        Negocio-->>Interfaz: Solicitar justificacion
        Usuario->>Interfaz: Ingresa justificacion
    end
    Interfaz->>Negocio: ConfirmarCierre(justificacion)
    Negocio->>Datos: Guardar cierre y marcar caja cerrada
    Negocio-->>Interfaz: Reporte de arqueo
```

## CJ-04 - Consultar Historial

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Accede a Historial de Cajas
    Interfaz->>Negocio: ListarCajasCerradas(filtros)
    Negocio->>Datos: Consultar sesiones cerradas
    Negocio-->>Interfaz: Listado de cierres
    Usuario->>Interfaz: Selecciona una sesion
    Interfaz->>Negocio: ObtenerReporteCaja(sessionId)
    Negocio->>Datos: Consultar ingresos, egresos y observaciones
    Negocio-->>Interfaz: Reporte completo
```

## PF-01 - Consultar y Buscar Profesionales

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Accede a Profesionales
    Interfaz->>Negocio: ListarProfesionales()
    Negocio->>Datos: Consultar equipo
    alt Listado vacio
        Negocio-->>Interfaz: Mensaje para crear primer profesional
    else Hay profesionales
        Negocio-->>Interfaz: Grilla de profesionales
    end
    Usuario->>Interfaz: Filtra por DNI o nombre
    Interfaz->>Negocio: BuscarProfesionales(criterio)
    Negocio->>Datos: Consultar coincidencias
    Negocio-->>Interfaz: Lista filtrada
```

## PF-02 - Crear Nuevo Profesional

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Clic en Nuevo Profesional
    Interfaz->>Interfaz: Abrir formulario
    Usuario->>Interfaz: Carga nombre, DNI y telefono
    Interfaz->>Negocio: CrearProfesional(profesional)
    Negocio->>Datos: Validar DNI unico
    alt DNI duplicado
        Negocio-->>Interfaz: Bloquear registro
    else Profesional valido
        Negocio->>Datos: Insertar profesional
        Negocio-->>Interfaz: Profesional creado
    end
```

## PF-03 - Editar Profesional

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Selecciona profesional y clic en Editar
    Interfaz->>Negocio: ObtenerProfesional(profesionalId)
    Negocio->>Datos: Buscar profesional
    Negocio-->>Interfaz: Datos actuales
    Usuario->>Interfaz: Modifica informacion
    Interfaz->>Negocio: ActualizarProfesional(profesional)
    Negocio->>Datos: Validar cambios
    Negocio->>Datos: Actualizar registro
    Negocio-->>Interfaz: Profesional actualizado
```

## PF-04 - Consultar Agenda Individual

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Accede a Agenda
    Interfaz->>Negocio: DeterminarVistaSegunRol(usuario)
    alt Rol Profesional
        Negocio->>Datos: Consultar agenda del profesional logueado
    else Admin o Recepcionista
        Usuario->>Interfaz: Selecciona profesional
        Interfaz->>Negocio: ObtenerAgendaProfesional(profesionalId)
        Negocio->>Datos: Consultar agenda del profesional
    end
    Negocio-->>Interfaz: Turnos y bloqueos individuales
    Interfaz->>Interfaz: Mostrar solo columna del profesional
```

## PF-05 - Desactivar Profesional

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Selecciona profesional y clic en Desactivar
    Interfaz->>Negocio: VerificarTurnosFuturos(profesionalId)
    Negocio->>Datos: Consultar turnos pendientes
    alt Tiene turnos futuros
        Negocio-->>Interfaz: Alertar para reasignar
    else Sin conflicto
        Negocio-->>Interfaz: Solicitar confirmacion
        Usuario->>Interfaz: Confirma
        Interfaz->>Negocio: DesactivarProfesional(profesionalId)
        Negocio->>Datos: Marcar como inactivo
        Negocio-->>Interfaz: Profesional desactivado
    end
```

## PF-06 - Eliminar Profesional

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Selecciona profesional y clic en Eliminar
    Interfaz->>Negocio: PuedeEliminarProfesional(profesionalId)
    Negocio->>Datos: Verificar turnos y ventas historicas
    alt Historial detectado
        Negocio-->>Interfaz: Rechazar y sugerir baja logica
    else Sin historial
        Negocio-->>Interfaz: Pedir confirmacion
        Usuario->>Interfaz: Confirma
        Interfaz->>Negocio: EliminarProfesional(profesionalId)
        Negocio->>Datos: DELETE profesional
        Negocio-->>Interfaz: Profesional eliminado
    end
```

## US-01 - Autenticacion de Usuario

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Interfaz-->>Usuario: Muestra Login
    Usuario->>Interfaz: Ingresa usuario y contrasena
    Interfaz->>Negocio: Autenticar(username, password)
    Negocio->>Datos: Buscar usuario por nombre
    Datos-->>Negocio: Usuario + hash + estado + rol
    Negocio->>Negocio: Comparar password con hash BCrypt
    alt Credenciales invalidas o cuenta inactiva
        Negocio-->>Interfaz: Error de acceso
    else Login valido
        Negocio-->>Interfaz: Perfil y permisos
        Interfaz->>Interfaz: Abrir menu principal
    end
```

## US-02 - Consultar y Buscar Usuarios

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Accede a Gestion de Usuarios
    Interfaz->>Negocio: ListarUsuarios()
    Negocio->>Datos: Consultar cuentas y roles
    Negocio-->>Interfaz: Tabla de usuarios
    Usuario->>Interfaz: Busca por usuario o rol
    Interfaz->>Negocio: BuscarUsuarios(criterio)
    Negocio->>Datos: Consultar coincidencias
    alt Sin coincidencias
        Negocio-->>Interfaz: Tabla vacia
    else Coincidencias
        Negocio-->>Interfaz: Usuarios filtrados
    end
```

## US-03 - Crear Nuevo Usuario

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Clic en Nuevo Usuario
    Interfaz->>Interfaz: Mostrar formulario
    Usuario->>Interfaz: Carga usuario, contrasena, DNI y rol
    Interfaz->>Negocio: CrearUsuario(datos)
    Negocio->>Datos: Validar usuario, DNI y telefono unicos
    alt Usuario duplicado o contrasenas no coinciden
        Negocio-->>Interfaz: Mensaje de validacion
    else Usuario valido
        Negocio->>Negocio: Generar hash BCrypt
        Negocio->>Datos: Insertar usuario
        Negocio-->>Interfaz: Usuario creado
    end
```

## US-04 - Editar y Cambiar Estado

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Selecciona cuenta y clic en Editar
    Interfaz->>Negocio: ObtenerUsuario(usuarioId)
    Negocio->>Datos: Buscar cuenta
    Negocio-->>Interfaz: Datos editables
    Usuario->>Interfaz: Modifica rol, nombre o estado
    Interfaz->>Negocio: ActualizarUsuario(datos)
    Negocio->>Datos: Validar unico administrador y caja abierta
    alt Cambio bloqueado por regla de seguridad
        Negocio-->>Interfaz: Rechazar modificacion
    else Cambio valido
        Negocio->>Datos: Actualizar cuenta
        Negocio-->>Interfaz: Usuario actualizado
    end
```

## US-05 - Recuperar y Restablecer Contrasena

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Email
    participant Datos
    Usuario->>Interfaz: Clic en Olvide mi contrasena e ingresa email
    Interfaz->>Negocio: EnviarTokenRecuperacion(email)
    Negocio->>Datos: Buscar usuario por email
    Negocio->>Datos: Guardar token de 6 digitos con vencimiento
    Negocio->>Email: Enviar codigo
    Usuario->>Interfaz: Ingresa token y nueva contrasena
    Interfaz->>Negocio: RestablecerContrasena(token, nuevaPass)
    Negocio->>Datos: Validar token vigente
    alt Token invalido o expirado
        Negocio-->>Interfaz: Error de recuperacion
    else Token valido
        Negocio->>Negocio: Hashear nueva contrasena
        Negocio->>Datos: Actualizar hash y consumir token
        Negocio-->>Interfaz: Contrasena actualizada
    end
```

## US-06 - Desactivar Usuario

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Selecciona usuario activo y clic en Desactivar
    Interfaz->>Interfaz: Mostrar alerta de consecuencias
    Usuario->>Interfaz: Confirma
    Interfaz->>Negocio: DesactivarUsuario(usuarioId, usuarioActual)
    Negocio->>Datos: Validar que no sea autobloqueo
    alt Es la propia cuenta o unico admin
        Negocio-->>Interfaz: Rechazar accion
    else Desactivacion valida
        Negocio->>Datos: Marcar usuario inactivo
        Negocio-->>Interfaz: Usuario desactivado
    end
```

## US-07 - Eliminar Usuario

```mermaid
sequenceDiagram
    actor Usuario
    participant Interfaz
    participant Negocio
    participant Datos
    Usuario->>Interfaz: Selecciona cuenta y clic en Eliminar
    Interfaz->>Negocio: PuedeEliminarUsuario(usuarioId)
    Negocio->>Datos: Verificar auditoria, ventas y cajas operadas
    alt Usuario con actividad
        Negocio-->>Interfaz: Rechazar y sugerir baja logica
    else Sin actividad
        Negocio-->>Interfaz: Solicitar confirmacion
        Usuario->>Interfaz: Confirma borrado
        Interfaz->>Negocio: EliminarUsuario(usuarioId)
        Negocio->>Datos: DELETE usuario
        Negocio-->>Interfaz: Usuario eliminado
    end
```


---

# Diagramas estructurales
## Diagrama Entidad-Relacion

```mermaid
erDiagram
    ROLES ||--o{ USERS : tiene
    USERS ||--o{ SALES : registra
    USERS ||--o{ CASH_SESSIONS : opera
    CLIENTS ||--o{ SALES : compra
    CLIENTS ||--o{ RESERVATIONS : agenda
    CLIENTS ||--o{ CLIENT_BALANCE_MOVEMENTS : cuenta_corriente
    SALES ||--|{ SALE_DETAILS : contiene
    SALES ||--o{ SALE_PAYMENTS : cobrada_con
    PRODUCTS ||--o{ SALE_DETAILS : vendido_en
    SERVICES ||--o{ SALE_DETAILS : facturado_en
    PRODUCTS ||--o{ STOCK_MOVEMENTS : kardex
    BRANDS ||--o{ PRODUCTS : marca
    FORMATS ||--o{ PRODUCTS : formato
    CATEGORIES ||--o{ PRODUCTS : clasifica
    CATEGORIES ||--o{ SERVICES : clasifica
    SERVICES ||--o{ SERVICE_PRODUCTS : consume
    PRODUCTS ||--o{ SERVICE_PRODUCTS : insumo_de
    PROFESSIONALS ||--o{ RESERVATIONS : atiende
    PROFESSIONALS ||--o{ PROFESSIONAL_SCHEDULES : horario
    SERVICES ||--o{ RESERVATIONS : servicio_del_turno
    CASH_SESSIONS ||--o{ CASH_MOVEMENTS : registra
    USERS ||--o{ AUDIT_LOGS : acciona
    CLIENTS {
        int ClientId PK
        decimal CreditLimit
        bool InformedConsentSigned
        bool IsActive
    }
    SALES {
        int SaleId PK
        int ClientId FK
        decimal TotalAmount
        decimal AmountPaid
        string Status
    }
    SALE_PAYMENTS {
        int PaymentId PK
        decimal Amount
        string PaymentMethod
    }
    CLIENT_BALANCE_MOVEMENTS {
        int MovementId PK
        decimal Amount
        string MovementType
    }
    CASH_SESSIONS {
        int SessionId PK
        decimal InitialBalance
        decimal SystemBalance
        int Status
    }
    CASH_MOVEMENTS {
        int MovementId PK
        int Type
        decimal Amount
        bool IsCancelled
    }
    RESERVATIONS {
        int ReservationId PK
        bool IsBlock
        string Status
        int SaleId FK
    }
```

## Diagrama de clases de dominio

```mermaid
classDiagram
    class Sale {
        +int SaleId
        +decimal TotalAmount
        +decimal AmountPaid
        +string Status
        +bool IsInternalSale
    }
    class SalePayment {
        +decimal Amount
        +string PaymentMethod
    }
    class Client {
        +decimal CreditLimit
        +bool InformedConsentSigned
    }
    class CashRegisterSession {
        +decimal InitialBalance
        +decimal SystemBalance
        +Close() void
        +ValidateCanAddMovement() void
    }
    class CashMovement {
        +int Type
        +decimal Amount
        +CreateIncomeMovement() CashMovement
        +CreateExpenseMovement() CashMovement
    }
    class VentaService {
        +ProcesarVentaAsync() void
        +RegistrarAbonoAsync() void
        +AnularVentaAsync() void
    }
    class CashRegisterService {
        +OpenCashRegisterAsync() void
        +CloseCashRegisterAsync() void
    }
    class ClienteService {
        +ObtenerDeudaDetallada() decimal
    }
    Sale "1" o-- "0..*" SalePayment
    Client "1" o-- "0..*" Sale
    CashRegisterSession "1" o-- "0..*" CashMovement
    VentaService ..> Sale : opera
    VentaService ..> CashRegisterService : usa
    ClienteService ..> Client : opera
    CashRegisterService ..> CashRegisterSession : opera
```
