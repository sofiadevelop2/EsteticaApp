-- Migración: Agrega columna DNI a la tabla Users
-- Ejecutar una sola vez en la base de datos
IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'DNI'
)
BEGIN
    ALTER TABLE Users ADD DNI nvarchar(20) NULL;
    PRINT 'Columna DNI agregada a Users correctamente.';
END
ELSE
BEGIN
    PRINT 'La columna DNI ya existe en Users.';
END
