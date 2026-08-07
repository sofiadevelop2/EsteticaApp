-- Migración: Agrega columna DNI a la tabla Clients
-- Ejecutar una sola vez en la base de datos de producción/desarrollo
IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'Clients' AND COLUMN_NAME = 'DNI'
)
BEGIN
    ALTER TABLE Clients ADD DNI nvarchar(20) NULL;
    PRINT 'Columna DNI agregada a Clients correctamente.';
END
ELSE
BEGIN
    PRINT 'La columna DNI ya existe en Clients.';
END
