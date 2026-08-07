-- =====================================================
-- SCRIPT DE CORRECCIONES - AMELIA SPA SYSTEM
-- =====================================================
-- Ejecutar en orden: 1, 2, 3, 4

-- =====================================================
-- 1. BALANCE EN CLIENTS -- OBSOLETO, NO reactivar
-- =====================================================
-- La columna Clients.Balance fue ELIMINADA a proposito: la deuda del cliente se
-- CALCULA del ledger ClientBalanceMovements (seccion 3), no se almacena. Este
-- bloque agregaba una columna muerta; se dejo neutralizado para no resucitarla si
-- el script se corre a mano. Ver database_schema.sql.
PRINT 'Balance en Clients: intencionalmente NO existe (deuda calculada del ledger).';

-- =====================================================
-- 2. COMPLETAR STOCKMOVEMENTS
-- =====================================================
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'StockMovements' AND COLUMN_NAME = 'StockBefore')
BEGIN
    ALTER TABLE StockMovements ADD StockBefore int NOT NULL DEFAULT 0;
    PRINT 'Columna StockBefore agregada a StockMovements';
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'StockMovements' AND COLUMN_NAME = 'StockAfter')
BEGIN
    ALTER TABLE StockMovements ADD StockAfter int NOT NULL DEFAULT 0;
    PRINT 'Columna StockAfter agregada a StockMovements';
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'StockMovements' AND COLUMN_NAME = 'Origin')
BEGIN
    ALTER TABLE StockMovements ADD Origin nvarchar(20) NOT NULL DEFAULT 'MANUAL';
    PRINT 'Columna Origin agregada a StockMovements';
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'StockMovements' AND COLUMN_NAME = 'SaleId')
BEGIN
    ALTER TABLE StockMovements ADD SaleId int NULL;
    PRINT 'Columna SaleId agregada a StockMovements';
END

-- =====================================================
-- 3. CREAR TABLA CLIENTBALANCEMOVEMENTS
-- =====================================================
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'ClientBalanceMovements')
BEGIN
    CREATE TABLE ClientBalanceMovements (
        MovementId int IDENTITY(1,1) PRIMARY KEY,
        ClientId int NOT NULL,
        MovementDate datetime NOT NULL DEFAULT GETDATE(),
        Amount decimal(18,2) NOT NULL,
        MovementType nvarchar(20) NOT NULL, -- 'PAYMENT', 'CHARGE', 'ADJUSTMENT'
        ReferenceId int NULL, -- SaleId o ReservationId según el tipo
        ReferenceType nvarchar(20) NULL, -- 'SALE', 'RESERVATION', 'MANUAL'
        Observations nvarchar(500) NULL,
        CreatedBy int NULL,
        CreatedAt datetime NOT NULL DEFAULT GETDATE()
    );
    
    -- Índices
    CREATE INDEX IX_ClientBalanceMovements_ClientId ON ClientBalanceMovements(ClientId);
    CREATE INDEX IX_ClientBalanceMovements_Date ON ClientBalanceMovements(MovementDate);
    
    PRINT 'Tabla ClientBalanceMovements creada';
END
ELSE
BEGIN
    PRINT 'Tabla ClientBalanceMovements ya existe';
END

-- =====================================================
-- 4. AGREGAR CONSTRAINT EN RESERVATIONS.STATUS
-- =====================================================
-- Primero limpiar valores viejos
UPDATE Reservations SET Status = 'Completado' WHERE Status = 'Pagada';
UPDATE Reservations SET Status = 'Cancelado'  WHERE Status = 'Bloqueado';
PRINT 'Valores viejos migrados';

-- Crear el constraint si no existe
IF NOT EXISTS (
    SELECT * FROM INFORMATION_SCHEMA.CHECK_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'CK_Reservations_Status'
)
BEGIN
    ALTER TABLE Reservations 
    ADD CONSTRAINT CK_Reservations_Status 
    CHECK (Status IN ('Pendiente', 'Confirmado', 'En Curso', 'Completado', 'Cancelado'));
    PRINT 'Constraint CK_Reservations_Status agregado';
END
ELSE
BEGIN
    PRINT 'Constraint CK_Reservations_Status ya existe';
END

-- =====================================================
-- RESUMEN DE CAMBIOS
-- =====================================================
PRINT '';
PRINT '=== RESUMEN DE CORRECCIONES APLICADAS ===';
PRINT 'Balance en Clients: intencionalmente NO existe (deuda calculada del ledger).';
PRINT 'StockMovements completado con: StockBefore, StockAfter, Origin, SaleId';
PRINT 'ClientBalanceMovements creada con estructura completa';
PRINT 'Reservations.Status con constraint de valores válidos';
PRINT '=== TODAS LAS CORRECCIONES COMPLETADAS ===';
PRINT '';
PRINT 'El sistema ahora está listo para las nuevas funcionalidades:';
PRINT '- Gestión de balance de clientes';
PRINT '- Control de stock mejorado';
PRINT '- Estados de reserva validados';
PRINT '- Movimientos de cuenta corriente';
