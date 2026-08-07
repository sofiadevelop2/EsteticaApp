-- =============================================
-- SCRIPT PARA LIMPIAR Y CARGAR BASE DE DATOS
-- =============================================
-- NEUTRALIZADO - NO EJECUTAR CONTRA LA BD REAL.
-- Script HISTORICO de reset inicial (wipe + seed de datos demo). Dos motivos:
--   1) DESTRUCTIVO: borra TODOS los datos reales (DELETE de todas las tablas).
--      Se decidio CONSERVAR la BD de produccion, no repoblarla.
--   2) STALE: su INSERT INTO Clients NO incluye DNI, que tras el blindaje es
--      requerido/unico -> fallaria o dejaria DNIs invalidos.
-- Se deja como referencia. El SET NOEXEC ON de abajo impide la ejecucion: para
-- correrlo a proposito (solo en una BD descartable), quitar esa linea.
SET NOEXEC ON;

-- 1. ELIMINAR DATOS EXISTENTES (en orden correcto por FK)
DELETE FROM SalePayments;
DELETE FROM SaleDetails;
DELETE FROM Sales;
DELETE FROM Reservations;
DELETE FROM ProfessionalServices;
DELETE FROM ProfessionalSchedules;
DELETE FROM StockMovements;
DELETE FROM CashMovements;
DELETE FROM CashRegisterSessions;
DELETE FROM Payments;
DELETE FROM AgendaLocks;
DELETE FROM Products;
DELETE FROM Services;
DELETE FROM Professionals;
DELETE FROM Clients;
DELETE FROM Categories;
DELETE FROM Brands;
DELETE FROM Formats;
DELETE FROM PaymentMethods;
DELETE FROM AuditLogs;
DELETE FROM Users;
DELETE FROM Roles;
GO

-- 2. RESEAR IDENTIDAD
DBCC CHECKIDENT ('Sales', RESEED, 0);
DBCC CHECKIDENT ('Clients', RESEED, 0);
DBCC CHECKIDENT ('Products', RESEED, 0);
DBCC CHECKIDENT ('Services', RESEED, 0);
DBCC CHECKIDENT ('Professionals', RESEED, 0);
DBCC CHECKIDENT ('Users', RESEED, 0);
DBCC CHECKIDENT ('Brands', RESEED, 0);
DBCC CHECKIDENT ('Categories', RESEED, 0);
DBCC CHECKIDENT ('Formats', RESEED, 0);
DBCC CHECKIDENT ('Roles', RESEED, 0);
DBCC CHECKIDENT ('PaymentMethods', RESEED, 0);
DBCC CHECKIDENT ('Reservations', RESEED, 0);
DBCC CHECKIDENT ('SaleDetails', RESEED, 0);
GO

-- 3. INSERTAR ROLES
SET IDENTITY_INSERT Roles ON;
INSERT INTO Roles (RoleId, Name) VALUES (1, 'Administrador');
INSERT INTO Roles (RoleId, Name) VALUES (2, 'Recepcionista');
INSERT INTO Roles (RoleId, Name) VALUES (3, 'Profesional');
SET IDENTITY_INSERT Roles OFF;
GO

-- 4. INSERTAR USUARIO ADMIN
SET IDENTITY_INSERT Users ON;
INSERT INTO Users (UserId, RoleId, Username, FirstName, LastName, DNI, Email, PasswordHash, PhoneNumber, IsActive, CreatedAt)
VALUES (1, 1, 'admin', 'Administrador', 'Sistema', NULL, 'admin@estetica.com', 'AQAAAAEAACcQAAAAEKqgkTjFQm3KZq5kL3J8J9wN8n7v6X5Y4Z3W2Q1R0T', '3764123456', 1, GETDATE());

INSERT INTO Users (UserId, RoleId, Username, FirstName, LastName, DNI, Email, PasswordHash, PhoneNumber, IsActive, CreatedAt)
VALUES (2, 1, 'soso', 'Usuario', 'Prueba', '12345678', 'soso@estetica.com', 'HASH_DE_EJEMPLO', '3764123456', 1, GETDATE());
SET IDENTITY_INSERT Users OFF;
GO

-- 5. INSERTAR CATEGORÍAS
SET IDENTITY_INSERT Categories ON;
INSERT INTO Categories (CategoryId, Name, IsActive, IsForServices) VALUES (1, 'Facial', 1, 1);
INSERT INTO Categories (CategoryId, Name, IsActive, IsForServices) VALUES (2, 'Corporal', 1, 1);
INSERT INTO Categories (CategoryId, Name, IsActive, IsForServices) VALUES (3, 'Cosmética', 1, 0);
INSERT INTO Categories (CategoryId, Name, IsActive, IsForServices) VALUES (4, 'Equipamiento', 1, 0);
SET IDENTITY_INSERT Categories OFF;
GO

-- 6. INSERTAR MARCAS Y FORMATOS
SET IDENTITY_INSERT Brands ON;
INSERT INTO Brands (BrandId, Name, IsActive) VALUES (1, 'L''Oréal', 1);
INSERT INTO Brands (BrandId, Name, IsActive) VALUES (2, 'Neutrogena', 1);
INSERT INTO Brands (BrandId, Name, IsActive) VALUES (3, 'Nivea', 1);
SET IDENTITY_INSERT Brands OFF;
GO

SET IDENTITY_INSERT Formats ON;
INSERT INTO Formats (FormatId, Name, IsActive) VALUES (1, '50ml', 1);
INSERT INTO Formats (FormatId, Name, IsActive) VALUES (2, '100ml', 1);
INSERT INTO Formats (FormatId, Name, IsActive) VALUES (3, '200ml', 1);
SET IDENTITY_INSERT Formats OFF;
GO

-- 7. INSERTAR PROFESIONALES
SET IDENTITY_INSERT Professionals ON;
INSERT INTO Professionals (ProfessionalId, FirstName, LastName, Email, PhoneNumber, Matricula, DNI, IsActive)
VALUES (1, 'María', 'González', 'maria@estetica.com', '3764123456', 'MP12345', '12345678', 1);

INSERT INTO Professionals (ProfessionalId, FirstName, LastName, Email, PhoneNumber, Matricula, DNI, IsActive)
VALUES (2, 'Laura', 'Martínez', 'laura@estetica.com', '3764123457', 'MP67890', '87654321', 1);
SET IDENTITY_INSERT Professionals OFF;
GO

-- 8. INSERTAR SERVICIOS
SET IDENTITY_INSERT Services ON;
INSERT INTO Services (ServiceId, CategoryId, Name, DurationMinutes, Price, Description, RequiresConsent, IsActive)
VALUES (1, 1, 'Limpieza Facial Profunda', 60, 5000, 'Limpieza profunda con extracción', 0, 1);

INSERT INTO Services (ServiceId, CategoryId, Name, DurationMinutes, Price, Description, RequiresConsent, IsActive)
VALUES (2, 2, 'Masaje Relajante', 90, 8000, 'Masaje con aceites esenciales', 0, 1);

INSERT INTO Services (ServiceId, CategoryId, Name, DurationMinutes, Price, Description, RequiresConsent, IsActive)
VALUES (3, 1, 'Tratamiento Anti-Aging', 45, 12000, 'Tratamiento con vitaminas y colágeno', 1, 1);
SET IDENTITY_INSERT Services OFF;
GO

-- 9. ASOCIAR SERVICIOS CON PROFESIONALES
INSERT INTO ProfessionalServices (ProfessionalId, ServiceId) VALUES (1, 1);
INSERT INTO ProfessionalServices (ProfessionalId, ServiceId) VALUES (1, 2);
INSERT INTO ProfessionalServices (ProfessionalId, ServiceId) VALUES (2, 1);
INSERT INTO ProfessionalServices (ProfessionalId, ServiceId) VALUES (2, 3);
GO

-- 10. INSERTAR PRODUCTOS
SET IDENTITY_INSERT Products ON;
INSERT INTO Products (ProductId, CategoryId, BrandId, FormatId, Name, Barcode, SellPrice, CostPrice, StockQuantity, MinStock, IsActive, IsForSale, IsForInternalUse)
VALUES (1, 3, 1, 1, 'Sérum Facial Vitamina C', '123456789', 3500, 2000, 50, 10, 1, 1, 1);

INSERT INTO Products (ProductId, CategoryId, BrandId, FormatId, Name, Barcode, SellPrice, CostPrice, StockQuantity, MinStock, IsActive, IsForSale, IsForInternalUse)
VALUES (2, 3, 2, 2, 'Crema Hidratante', '987654321', 2800, 1500, 30, 5, 1, 1, 1);

INSERT INTO Products (ProductId, CategoryId, BrandId, FormatId, Name, Barcode, SellPrice, CostPrice, StockQuantity, MinStock, IsActive, IsForSale, IsForInternalUse)
VALUES (3, 4, 3, 3, 'Aceite Corporal', '456789123', 4500, 2500, 20, 8, 1, 1, 1);
SET IDENTITY_INSERT Products OFF;
GO

-- 11. INSERTAR CLIENTES
SET IDENTITY_INSERT Clients ON;
INSERT INTO Clients (ClientId, FirstName, LastName, Email, PhoneNumber, IsActive, CreatedAt, Allergies, Conditions, ClientPreferences, InformedConsentSigned, ConsentStatus)
VALUES (1, 'Ana', 'Pérez', 'ana@email.com', '3764111222', 1, GETDATE(), 'Ninguna', 'Piel sensible', 'Prefiere productos naturales', 1, 'Al día');

INSERT INTO Clients (ClientId, FirstName, LastName, Email, PhoneNumber, IsActive, CreatedAt, Allergies, Conditions, ClientPreferences, InformedConsentSigned, ConsentStatus)
VALUES (2, 'Carlos', 'Rodríguez', 'carlos@email.com', '3764133445', 1, GETDATE(), 'Látex', 'Acné', 'Productos sin alcohol', 1, 'Pendiente');
SET IDENTITY_INSERT Clients OFF;
GO

-- 12. INSERTAR MÉTODOS DE PAGO
SET IDENTITY_INSERT PaymentMethods ON;
INSERT INTO PaymentMethods (MethodId, Name) VALUES (1, 'Efectivo');
INSERT INTO PaymentMethods (MethodId, Name) VALUES (2, 'Transferencia Bancaria');
INSERT INTO PaymentMethods (MethodId, Name) VALUES (3, 'Tarjeta de Crédito');
INSERT INTO PaymentMethods (MethodId, Name) VALUES (4, 'Billetera Digital');
SET IDENTITY_INSERT PaymentMethods OFF;
GO

-- 13. INSERTAR VENTAS DE EJEMPLO
SET IDENTITY_INSERT Sales ON;
INSERT INTO Sales (SaleId, SaleDate, ClientId, ProfessionalId, TotalAmount, IsInternalSale, Status, AmountPaid, UserId, NumeroVenta, PaymentMethod)
VALUES (1, GETDATE(), 1, 1, 13000, 0, 'COMPLETADA', 13000, 1, 'V0001', 'Efectivo');
SET IDENTITY_INSERT Sales OFF;
GO

SET IDENTITY_INSERT SaleDetails ON;
INSERT INTO SaleDetails (DetailId, SaleId, ProductId, ItemName, Quantity, UnitPrice, SubTotal)
VALUES (1, 1, 1, 'Sérum Facial Vitamina C', 1, 3500, 3500);

INSERT INTO SaleDetails (DetailId, SaleId, ServiceId, ItemName, Quantity, UnitPrice, SubTotal)
VALUES (2, 1, 1, 'Limpieza Facial Profunda', 1, 5000, 5000);

INSERT INTO SaleDetails (DetailId, SaleId, ProductId, ItemName, Quantity, UnitPrice, SubTotal)
VALUES (3, 1, 3, 'Aceite Corporal', 1, 4500, 4500);
SET IDENTITY_INSERT SaleDetails OFF;
GO

-- 14. INSERTAR RESERVAS DE EJEMPLO
SET IDENTITY_INSERT Reservations ON;
INSERT INTO Reservations (ReservationId, ClientId, ProfessionalId, ServiceId, Date, EndDate, AgreedPrice, Status, IsBlock, Title, PaymentMethod)
VALUES (1, 2, 2, 2, DATEADD(day, 1, GETDATE()), DATEADD(minute, 90, DATEADD(day, 1, GETDATE())), 8000, 'Pendiente', 0, 'Masaje Relajante - Carlos Rodríguez', 'Transferencia');
SET IDENTITY_INSERT Reservations OFF;
GO

-- 15. INSERTAR HORARIOS PROFESIONALES
SET IDENTITY_INSERT ProfessionalSchedules ON;
INSERT INTO ProfessionalSchedules (ScheduleId, ProfessionalId, DayOfWeek, StartTime, EndTime, IsWorkingDay)
VALUES (1, 1, 1, '09:00', '18:00', 1); -- Lunes
INSERT INTO ProfessionalSchedules (ScheduleId, ProfessionalId, DayOfWeek, StartTime, EndTime, IsWorkingDay)
VALUES (2, 1, 2, '09:00', '18:00', 1); -- Martes
INSERT INTO ProfessionalSchedules (ScheduleId, ProfessionalId, DayOfWeek, StartTime, EndTime, IsWorkingDay)
VALUES (3, 1, 3, '09:00', '18:00', 1); -- Miércoles
INSERT INTO ProfessionalSchedules (ScheduleId, ProfessionalId, DayOfWeek, StartTime, EndTime, IsWorkingDay)
VALUES (4, 1, 4, '09:00', '18:00', 1); -- Jueves
INSERT INTO ProfessionalSchedules (ScheduleId, ProfessionalId, DayOfWeek, StartTime, EndTime, IsWorkingDay)
VALUES (5, 1, 5, '09:00', '18:00', 1); -- Viernes

INSERT INTO ProfessionalSchedules (ScheduleId, ProfessionalId, DayOfWeek, StartTime, EndTime, IsWorkingDay)
VALUES (6, 2, 1, '10:00', '19:00', 1); -- Lunes
INSERT INTO ProfessionalSchedules (ScheduleId, ProfessionalId, DayOfWeek, StartTime, EndTime, IsWorkingDay)
VALUES (7, 2, 2, '10:00', '19:00', 1); -- Martes
INSERT INTO ProfessionalSchedules (ScheduleId, ProfessionalId, DayOfWeek, StartTime, EndTime, IsWorkingDay)
VALUES (8, 2, 3, '10:00', '19:00', 1); -- Miércoles
INSERT INTO ProfessionalSchedules (ScheduleId, ProfessionalId, DayOfWeek, StartTime, EndTime, IsWorkingDay)
VALUES (9, 2, 4, '10:00', '19:00', 1); -- Jueves
INSERT INTO ProfessionalSchedules (ScheduleId, ProfessionalId, DayOfWeek, StartTime, EndTime, IsWorkingDay)
VALUES (10, 2, 5, '10:00', '19:00', 1); -- Viernes
SET IDENTITY_INSERT ProfessionalSchedules OFF;
GO

PRINT 'Base de datos limpiada y cargada exitosamente';
PRINT 'Usuario: admin / Password: REMOVIDO';
