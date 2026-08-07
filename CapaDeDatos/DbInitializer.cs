using System;
using System.Linq;
using CapaEntidad;
using Microsoft.EntityFrameworkCore;

namespace CapaDeDatos
{
    public static class DbInitializer
    {
        public static void Initialize(SpaContext context)
        {
            context.Database.EnsureCreated();
            EnsureCompatibilityPatches(context);

            EnsureRoles(context);
            EnsureDemoDataIfEnabled(context);
        }

        private static void EnsureCompatibilityPatches(SpaContext context)
        {
            context.Database.ExecuteSqlRaw(@"
IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'DNI'
)
BEGIN
    ALTER TABLE Users ADD DNI nvarchar(20) NULL;
END");

            // Compat: algunos entornos antiguos no tenían DNI en Clients
            context.Database.ExecuteSqlRaw(@"
IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'Clients' AND COLUMN_NAME = 'DNI'
)
BEGIN
    ALTER TABLE Clients ADD DNI nvarchar(20) NULL;
END");

            // Límite de compras (deuda pendiente) por cliente. null = sin límite.
            context.Database.ExecuteSqlRaw(@"
IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'Clients' AND COLUMN_NAME = 'CreditLimit'
)
BEGIN
    ALTER TABLE Clients ADD CreditLimit decimal(18,2) NULL;
END");

            context.Database.ExecuteSqlRaw(@"
IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'Clients' AND COLUMN_NAME = 'ConsentSignedAt'
)
BEGIN
    ALTER TABLE Clients ADD ConsentSignedAt datetime2 NULL;
END

IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'Clients' AND COLUMN_NAME = 'ConsentDocumentPath'
)
BEGIN
    ALTER TABLE Clients ADD ConsentDocumentPath nvarchar(500) NULL;
END");

            // Compat: flag IsForServices en Categories (necesario para filtrar categorías)
            context.Database.ExecuteSqlRaw(@"
IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'Categories' AND COLUMN_NAME = 'IsForServices'
)
BEGIN
    ALTER TABLE Categories ADD IsForServices bit NOT NULL DEFAULT 0;
END");

            // Compat: columnas agregadas luego en Services
            context.Database.ExecuteSqlRaw(@"
IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'Services' AND COLUMN_NAME = 'RequiresConsent'
)
BEGIN
    ALTER TABLE Services ADD RequiresConsent bit NOT NULL DEFAULT 0;
END

IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'Services' AND COLUMN_NAME = 'Description'
)
BEGIN
    ALTER TABLE Services ADD Description nvarchar(MAX) NULL;
END");

            // Compat: columnas opcionales de Reservations agregadas luego de la creación inicial
            context.Database.ExecuteSqlRaw(@"
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Reservations' AND COLUMN_NAME = 'Title')
BEGIN
    ALTER TABLE Reservations ADD Title nvarchar(500) NULL;
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Reservations' AND COLUMN_NAME = 'Observation')
BEGIN
    ALTER TABLE Reservations ADD Observation nvarchar(MAX) NULL;
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Reservations' AND COLUMN_NAME = 'BlockReason')
BEGIN
    ALTER TABLE Reservations ADD BlockReason nvarchar(MAX) NULL;
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Reservations' AND COLUMN_NAME = 'PaymentMethod')
BEGIN
    ALTER TABLE Reservations ADD PaymentMethod nvarchar(100) NULL;
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Reservations' AND COLUMN_NAME = 'EndDate')
BEGIN
    ALTER TABLE Reservations ADD EndDate datetime2 NOT NULL DEFAULT '0001-01-01';
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Reservations' AND COLUMN_NAME = 'SaleId')
BEGIN
    ALTER TABLE Reservations ADD SaleId int NULL;
END");

            // Compat: normaliza la columna de saldo inicial. EF usa la propiedad C# 'InitialBalance' → columna DB 'InitialBalance'.
            // Caso 1: solo existe OpeningBalance → renombrar.
            // Caso 2: existen ambas → eliminar OpeningBalance (sobrante de migraciones oscilantes).
            context.Database.ExecuteSqlRaw(@"
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CashRegisterSessions' AND COLUMN_NAME = 'OpeningBalance')
   AND NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CashRegisterSessions' AND COLUMN_NAME = 'InitialBalance')
BEGIN
    EXEC sp_rename 'CashRegisterSessions.OpeningBalance', 'InitialBalance', 'COLUMN';
END

IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CashRegisterSessions' AND COLUMN_NAME = 'OpeningBalance')
   AND EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CashRegisterSessions' AND COLUMN_NAME = 'InitialBalance')
BEGIN
    DECLARE @con NVARCHAR(200);
    SELECT @con = dc.name
    FROM sys.default_constraints dc
    JOIN sys.columns c ON dc.parent_object_id = c.object_id AND dc.parent_column_id = c.column_id
    JOIN sys.tables t ON c.object_id = t.object_id
    WHERE t.name = 'CashRegisterSessions' AND c.name = 'OpeningBalance';
    IF @con IS NOT NULL
        EXEC('ALTER TABLE CashRegisterSessions DROP CONSTRAINT ' + @con);
    ALTER TABLE CashRegisterSessions DROP COLUMN OpeningBalance;
END");

            context.Database.ExecuteSqlRaw(@"
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CashRegisterSessions' AND COLUMN_NAME = 'OpeningBalanceReported')
BEGIN
    ALTER TABLE CashRegisterSessions ADD OpeningBalanceReported decimal(18,2) NULL;
END
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CashRegisterSessions' AND COLUMN_NAME = 'SystemBalance')
BEGIN
    ALTER TABLE CashRegisterSessions ADD SystemBalance decimal(18,2) NULL;
END
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CashRegisterSessions' AND COLUMN_NAME = 'ClosingBalanceReported')
BEGIN
    ALTER TABLE CashRegisterSessions ADD ClosingBalanceReported decimal(18,2) NULL;
END
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CashRegisterSessions' AND COLUMN_NAME = 'CreatedBy')
BEGIN
    ALTER TABLE CashRegisterSessions ADD CreatedBy int NOT NULL DEFAULT 0;
END
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CashRegisterSessions' AND COLUMN_NAME = 'ClosedBy')
BEGIN
    ALTER TABLE CashRegisterSessions ADD ClosedBy int NULL;
END
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CashRegisterSessions' AND COLUMN_NAME = 'Notes')
BEGIN
    ALTER TABLE CashRegisterSessions ADD Notes nvarchar(MAX) NULL;
END");

            // Compat: columnas de CashMovements agregadas luego de la creación inicial
            context.Database.ExecuteSqlRaw(@"
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CashMovements' AND COLUMN_NAME = 'CreatedBy')
BEGIN
    ALTER TABLE CashMovements ADD CreatedBy int NOT NULL DEFAULT 0;
END
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CashMovements' AND COLUMN_NAME = 'IsCancelled')
BEGIN
    ALTER TABLE CashMovements ADD IsCancelled bit NOT NULL DEFAULT 0;
END
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CashMovements' AND COLUMN_NAME = 'CancelledAt')
BEGIN
    ALTER TABLE CashMovements ADD CancelledAt datetime2 NULL;
END
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CashMovements' AND COLUMN_NAME = 'CancelledBy')
BEGIN
    ALTER TABLE CashMovements ADD CancelledBy int NULL;
END
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CashMovements' AND COLUMN_NAME = 'CancellationReason')
BEGIN
    ALTER TABLE CashMovements ADD CancellationReason nvarchar(MAX) NULL;
END
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CashMovements' AND COLUMN_NAME = 'PaymentId')
BEGIN
    ALTER TABLE CashMovements ADD PaymentId int NULL;
END
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CashMovements' AND COLUMN_NAME = 'ReferenceType')
BEGIN
    ALTER TABLE CashMovements ADD ReferenceType nvarchar(200) NOT NULL DEFAULT 'Sistema';
END
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CashMovements' AND COLUMN_NAME = 'ReferenceId')
BEGIN
    ALTER TABLE CashMovements ADD ReferenceId int NULL;
END
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CashMovements' AND COLUMN_NAME = 'PaymentMethod')
BEGIN
    ALTER TABLE CashMovements ADD PaymentMethod int NOT NULL DEFAULT 0;
END");

            // Compat: tabla ProfessionalSchedules agregada luego de la creación inicial de la BD
            context.Database.ExecuteSqlRaw(@"
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'ProfessionalSchedules')
BEGIN
    CREATE TABLE [ProfessionalSchedules] (
        [ScheduleId]      int  IDENTITY(1,1) NOT NULL,
        [ProfessionalId]  int  NOT NULL,
        [DayOfWeek]       int  NOT NULL,
        [StartTime]       time NOT NULL,
        [EndTime]         time NOT NULL,
        [IsWorkingDay]    bit  NOT NULL,
        CONSTRAINT [PK_ProfessionalSchedules] PRIMARY KEY ([ScheduleId]),
        CONSTRAINT [FK_ProfessionalSchedules_Professionals_ProfessionalId]
            FOREIGN KEY ([ProfessionalId]) REFERENCES [Professionals] ([ProfessionalId]) ON DELETE CASCADE
    );
END");

            // Compat: Sales.IsInternalSale fue creado NOT NULL sin DEFAULT.
            // EF Core 8 omite la columna en INSERT cuando el valor es el sentinel (false),
            // y SQL falla con "cannot insert NULL" porque no hay default que cubra esa omisión.
            context.Database.ExecuteSqlRaw(@"
IF NOT EXISTS (
    SELECT 1 FROM sys.default_constraints dc
    JOIN sys.columns c ON dc.parent_object_id = c.object_id AND dc.parent_column_id = c.column_id
    JOIN sys.tables t ON c.object_id = t.object_id
    WHERE t.name = 'Sales' AND c.name = 'IsInternalSale'
)
BEGIN
    ALTER TABLE Sales ADD CONSTRAINT DF_Sales_IsInternalSale DEFAULT 0 FOR IsInternalSale;
END");

            // Compat: ClientBalanceMovements quedó con esquema viejo.
            // El entity declara 6 columnas que la tabla no tiene → INSERT falla con "Invalid column name".
            context.Database.ExecuteSqlRaw(@"
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'ClientBalanceMovements' AND COLUMN_NAME = 'MovementDate')
BEGIN
    ALTER TABLE ClientBalanceMovements ADD MovementDate datetime2 NOT NULL DEFAULT GETDATE();
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'ClientBalanceMovements' AND COLUMN_NAME = 'MovementType')
BEGIN
    ALTER TABLE ClientBalanceMovements ADD MovementType nvarchar(50) NOT NULL DEFAULT 'PAYMENT';
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'ClientBalanceMovements' AND COLUMN_NAME = 'ReferenceId')
BEGIN
    ALTER TABLE ClientBalanceMovements ADD ReferenceId int NULL;
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'ClientBalanceMovements' AND COLUMN_NAME = 'ReferenceType')
BEGIN
    ALTER TABLE ClientBalanceMovements ADD ReferenceType nvarchar(50) NOT NULL DEFAULT 'SALE';
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'ClientBalanceMovements' AND COLUMN_NAME = 'Observations')
BEGIN
    ALTER TABLE ClientBalanceMovements ADD Observations nvarchar(MAX) NULL;
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'ClientBalanceMovements' AND COLUMN_NAME = 'CreatedBy')
BEGIN
    ALTER TABLE ClientBalanceMovements ADD CreatedBy int NOT NULL DEFAULT 0;
END");

            // Compat: estado de reservas unificado a 'Completado'. El código antes usaba
            // 'Pagada' para indicar "cobrada" y 'Completado' para "atendida"; ahora hay
            // un único estado final 'Completado' (ReservationService.CompletarReserva).
            // 1) Migramos los registros viejos.
            // 2) Reemplazamos el CHECK constraint para sacar 'Pagada' del conjunto válido.
            context.Database.ExecuteSqlRaw(@"
IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_Reservations_Status')
BEGIN
    ALTER TABLE Reservations DROP CONSTRAINT CK_Reservations_Status;
END

UPDATE Reservations SET Status = 'Completado' WHERE Status = 'Pagada';

ALTER TABLE Reservations ADD CONSTRAINT CK_Reservations_Status
CHECK ([Status] IN ('Pendiente', 'Confirmado', 'En Curso', 'Completado', 'Cancelado'));");

            // ServiceProducts: tabla nueva para la funcionalidad de consumo interno automático
            // por servicio. Asocia cada Servicio con los Productos (uso profesional) que se
            // descuentan del stock al completar la reserva, junto con la cantidad por atención.
            // DIAGNÓSTICO TEMPORAL: ejecutamos en un try/catch propio y verificamos creación
            // efectiva para distinguir entre "patch no corrió" / "corrió pero falló silencioso"
            // / "corrió en otra BD". Quitar después de confirmar que la tabla existe.
            try
            {
                System.Diagnostics.Debug.WriteLine("[DbInitializer] Ejecutando patch ServiceProducts...");

                context.Database.ExecuteSqlRaw(@"
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'ServiceProducts')
BEGIN
    CREATE TABLE [ServiceProducts] (
        [ServiceProductId] int IDENTITY(1,1) NOT NULL,
        [ServiceId]        int NOT NULL,
        [ProductId]        int NOT NULL,
        [Quantity]         decimal(18,2) NOT NULL,
        CONSTRAINT [PK_ServiceProducts] PRIMARY KEY ([ServiceProductId]),
        CONSTRAINT [FK_ServiceProducts_Services_ServiceId]
            FOREIGN KEY ([ServiceId]) REFERENCES [Services] ([ServiceId]) ON DELETE CASCADE,
        CONSTRAINT [FK_ServiceProducts_Products_ProductId]
            FOREIGN KEY ([ProductId]) REFERENCES [Products] ([ProductId]) ON DELETE NO ACTION
    );

    CREATE UNIQUE INDEX [IX_ServiceProducts_ServiceId_ProductId]
        ON [ServiceProducts] ([ServiceId], [ProductId]);
END");

                // Verificación post-patch: ¿realmente quedó la tabla?
                var conn = context.Database.GetDbConnection();
                if (conn.State != System.Data.ConnectionState.Open) conn.Open();
                int tablaExiste;
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'ServiceProducts'";
                    tablaExiste = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
                }

                string dbName = conn.Database;
                string dataSrc = conn.DataSource;
                System.Diagnostics.Debug.WriteLine($"[DbInitializer] ServiceProducts existe={tablaExiste} en {dataSrc}/{dbName}");

                if (tablaExiste == 0)
                {
                    throw new Exception(
                        $"Patch ServiceProducts corrió sin error pero la tabla NO existe.\n" +
                        $"Server: {dataSrc}\nDatabase: {dbName}\n" +
                        $"Revisar permisos del usuario SQL o si la BD es la esperada.");
                }
            }
            catch (Exception ex)
            {
                var conn = context.Database.GetDbConnection();
                throw new Exception(
                    $"Falló el patch ServiceProducts.\n" +
                    $"Server: {conn.DataSource}\nDatabase: {conn.Database}\n" +
                    $"Error: {ex.Message}\n" +
                    $"Inner: {ex.InnerException?.Message ?? "(ninguno)"}", ex);
            }

            // Compat: SalePayments — datos de tarjeta (Débito/Crédito) para el ticket
            context.Database.ExecuteSqlRaw(@"
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'SalePayments' AND COLUMN_NAME = 'EntidadBancaria')
BEGIN
    ALTER TABLE SalePayments ADD EntidadBancaria nvarchar(150) NULL;
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'SalePayments' AND COLUMN_NAME = 'NumeroTransaccion')
BEGIN
    ALTER TABLE SalePayments ADD NumeroTransaccion nvarchar(100) NULL;
END");

            // Compat: SalePayments — extras de tarjeta y transferencia para el rediseño del carrito
            context.Database.ExecuteSqlRaw(@"
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'SalePayments' AND COLUMN_NAME = 'CardLastDigits')
BEGIN
    ALTER TABLE SalePayments ADD CardLastDigits nvarchar(4) NULL;
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'SalePayments' AND COLUMN_NAME = 'Installments')
BEGIN
    ALTER TABLE SalePayments ADD Installments int NULL;
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'SalePayments' AND COLUMN_NAME = 'TransferReference')
BEGIN
    ALTER TABLE SalePayments ADD TransferReference nvarchar(100) NULL;
END");

            // Blindaje BD: DNI/Email de Usuario y DNI de Cliente son únicos a nivel BD (antes solo
            // se validaban en código). Los índices no están en el modelo EF, así que una BD nueva
            // nacería sin ellos. Cada bloque es idempotente y auto-protegido: solo aplica si aún no
            // existe y si los datos actuales no lo violan (no rompe instalaciones viejas con basura).
            context.Database.ExecuteSqlRaw(@"
-- Users.DNI -> NOT NULL (solo si es nullable hoy y no hay nulls que romperían el ALTER)
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='Users' AND COLUMN_NAME='DNI' AND IS_NULLABLE='YES')
   AND NOT EXISTS (SELECT 1 FROM Users WHERE DNI IS NULL)
BEGIN
    ALTER TABLE Users ALTER COLUMN DNI nvarchar(20) NOT NULL;
END

-- UNIQUE Users.DNI
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='UX_Users_DNI' AND object_id=OBJECT_ID('Users'))
   AND NOT EXISTS (SELECT DNI FROM Users GROUP BY DNI HAVING COUNT(*) > 1)
BEGIN
    CREATE UNIQUE INDEX UX_Users_DNI ON Users(DNI);
END

-- UNIQUE Users.Email
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='UX_Users_Email' AND object_id=OBJECT_ID('Users'))
   AND NOT EXISTS (SELECT Email FROM Users GROUP BY Email HAVING COUNT(*) > 1)
BEGIN
    CREATE UNIQUE INDEX UX_Users_Email ON Users(Email);
END

-- UNIQUE Clients.DNI (faltaba en DbInitializer; hoy solo estaba en database_schema.sql)
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='UX_Clients_DNI' AND object_id=OBJECT_ID('Clients'))
   AND NOT EXISTS (SELECT DNI FROM Clients WHERE DNI IS NOT NULL GROUP BY DNI HAVING COUNT(*) > 1)
BEGIN
    CREATE UNIQUE INDEX UX_Clients_DNI ON Clients(DNI) WHERE DNI IS NOT NULL;
END");
        }

        private static void EnsureRoles(SpaContext context)
        {
            if (context.Roles.Any()) return;

            var roles = new[]
            {
                new Role { Name = "Administrador General" },
                new Role { Name = "Recepcionista" },
                new Role { Name = "Staff / Profesional" }
            };

            context.Roles.AddRange(roles);
            context.SaveChanges();
        }

        private static void EnsureDemoDataIfEnabled(SpaContext context)
        {
#if DEBUG
            SeedDemoDataIfEmpty(context);
#else
            if (string.Equals(Environment.GetEnvironmentVariable("AMELIA_DEMO_DATA"), "1", StringComparison.OrdinalIgnoreCase))
                SeedDemoDataIfEmpty(context);
#endif
        }

        private static void SeedDemoDataIfEmpty(SpaContext context)
        {
            // Importante: solo se ejecuta si las tablas están vacías.
            // No “pisamos” datos reales.

            if (!context.Services.Any())
            {
                int GetOrCreateServiceCategoryId(string name)
                {
                    var existing = context.Categories.FirstOrDefault(c => c.IsForServices && c.Name == name);
                    if (existing != null) return existing.CategoryId;

                    var created = new Category { Name = name, IsActive = true, IsForServices = true };
                    context.Categories.Add(created);
                    context.SaveChanges();
                    return created.CategoryId;
                }

                context.Services.AddRange(
                    new Service { Name = "Corte + Blow Dry", CategoryId = GetOrCreateServiceCategoryId("Corte"), DurationMinutes = 60, Price = 6500m, Description = "Corte personalizado + secado.", RequiresConsent = false, IsActive = true },
                    new Service { Name = "Corte degradé", CategoryId = GetOrCreateServiceCategoryId("Corte"), DurationMinutes = 45, Price = 5500m, Description = "Degradé + diseño de línea.", RequiresConsent = false, IsActive = true },
                    new Service { Name = "Retorno raíz", CategoryId = GetOrCreateServiceCategoryId("Color"), DurationMinutes = 60, Price = 8500m, Description = "Retoque de raíz con color.", RequiresConsent = false, IsActive = true },
                    new Service { Name = "Coloración + Matiz", CategoryId = GetOrCreateServiceCategoryId("Color"), DurationMinutes = 90, Price = 14000m, Description = "Color completo + matiz.", RequiresConsent = true, IsActive = true },
                    new Service { Name = "Balayage completo", CategoryId = GetOrCreateServiceCategoryId("Color"), DurationMinutes = 150, Price = 22000m, Description = "Balayage full head.", RequiresConsent = true, IsActive = true },
                    new Service { Name = "Botox capilar", CategoryId = GetOrCreateServiceCategoryId("Tratamiento"), DurationMinutes = 120, Price = 15800m, Description = "Tratamiento nutritivo.", RequiresConsent = false, IsActive = true },
                    new Service { Name = "Limpieza facial", CategoryId = GetOrCreateServiceCategoryId("Facial"), DurationMinutes = 60, Price = 9000m, Description = "Limpieza + hidratación.", RequiresConsent = false, IsActive = true }
                );
                context.SaveChanges();
            }

            if (!context.Clients.Any())
            {
                context.Clients.AddRange(
                    new Client
                    {
                        FirstName = "Sofía",
                        LastName = "Gómez",
                        DNI = "32123456",
                        Email = "sofia.gomez@example.com",
                        PhoneNumber = "11-5555-0101",
                        IsActive = true,
                        CreatedAt = DateTime.Now,
                        InformedConsentSigned = false
                    },
                    new Client
                    {
                        FirstName = "Valentina",
                        LastName = "Pérez",
                        DNI = "28987654",
                        Email = "valen.perez@example.com",
                        PhoneNumber = "11-5555-0202",
                        IsActive = true,
                        CreatedAt = DateTime.Now,
                        InformedConsentSigned = true,
                        ConsentStatus = "Firmado"
                    },
                    new Client
                    {
                        FirstName = "Camila",
                        LastName = "Ruiz",
                        DNI = "30111222",
                        Email = "camila.ruiz@example.com",
                        PhoneNumber = "11-5555-0303",
                        IsActive = true,
                        CreatedAt = DateTime.Now,
                        InformedConsentSigned = false
                    }
                );
                context.SaveChanges();
            }
        }
    }
}
