-- =============================================================================
-- Esquema de base de datos AMELIA (Estética) — regenerado desde la BD real
-- Fuente: introspección de SpaSystemDB (la base gestionada por EF Core).
-- Refleja el modelo de producción. La columna Clients.Balance fue ELIMINADA
-- a propósito: la deuda del cliente es CALCULADA (ventas pendientes + reservas
-- vencidas), nunca almacenada. Ver nota al pie para bases existentes.
-- =============================================================================

-- Tabla AgendaLocks
CREATE TABLE AgendaLocks (
    LockId int NOT NULL PRIMARY KEY IDENTITY,
    ProfessionalId int NOT NULL,
    StartDate datetime NOT NULL,
    EndDate datetime NOT NULL,
    Reason nvarchar(200) NULL,
    CreatedAt datetime NULL
);

-- Tabla AuditLogs (auditoría transversal de todas las operaciones)
CREATE TABLE AuditLogs (
    Id int NOT NULL PRIMARY KEY IDENTITY,
    Accion nvarchar(MAX) NULL,
    Detalles nvarchar(MAX) NULL,
    Fecha datetime2 NOT NULL,
    Modulo nvarchar(255) NULL,
    UserId int NULL,
    UserNameSnapshot nvarchar(255) NULL
);

-- Tabla Brands
CREATE TABLE Brands (
    BrandId int NOT NULL PRIMARY KEY IDENTITY,
    Name nvarchar(100) NOT NULL,
    IsActive bit NOT NULL
);

-- Tabla CashMovements (ingresos/egresos/apertura/ajuste de cada sesión de caja)
CREATE TABLE CashMovements (
    MovementId int NOT NULL PRIMARY KEY IDENTITY,
    SessionId int NOT NULL,
    UserId int NOT NULL,
    Type int NOT NULL,               -- 0=Apertura,1=Ingreso,2=Egreso,3=Ajuste (enum)
    ReferenceType nvarchar(50) NULL,
    Amount decimal(18,2) NOT NULL,
    Description nvarchar(MAX) NULL,
    Date datetime2 NOT NULL,
    PaymentMethod int NULL,
    ReferenceId int NULL,
    PaymentId int NULL,
    CreatedBy int NULL,
    IsCancelled bit NOT NULL,
    CancelledBy int NULL,
    CancelledAt datetime2 NULL,
    CancellationReason nvarchar(500) NULL
);

-- Tabla CashRegisterSessions (sesión/turno de caja; el saldo se calcula desde CashMovements)
CREATE TABLE CashRegisterSessions (
    SessionId int NOT NULL PRIMARY KEY IDENTITY,
    UserId int NOT NULL,
    OpenDate datetime NOT NULL,
    CloseDate datetime NULL,
    InitialBalance decimal(18,2) NOT NULL,
    FinalBalance decimal(18,2) NULL,
    SystemBalance decimal(18,2) NULL,
    OpeningBalanceReported decimal(18,2) NULL,
    ClosingBalanceReported decimal(18,2) NULL,
    Status int NOT NULL,             -- 0=Abierta, 1=Cerrada (enum)
    CreatedBy int NULL,
    ClosedBy int NULL,
    Notes nvarchar(1000) NULL
);

-- Tabla Categories (compartida por Productos y Servicios; IsForServices distingue)
CREATE TABLE Categories (
    CategoryId int NOT NULL PRIMARY KEY IDENTITY,
    Name nvarchar(100) NOT NULL,
    IsActive bit NOT NULL,
    IsForServices bit NOT NULL
);

-- Tabla ClientBalanceMovements (libro mayor de la cuenta corriente del cliente)
CREATE TABLE ClientBalanceMovements (
    MovementId int NOT NULL PRIMARY KEY IDENTITY,
    ClientId int NOT NULL,
    SaleId int NULL,
    Amount decimal(18,2) NOT NULL,
    Description nvarchar(200) NULL,
    CreatedAt datetime2 NOT NULL,
    UserId int NOT NULL,
    MovementDate datetime2 NOT NULL,
    MovementType nvarchar(50) NOT NULL,   -- PAYMENT / CHARGE / ADJUSTMENT
    ReferenceId int NULL,
    ReferenceType nvarchar(50) NOT NULL,  -- SALE / RESERVATION / MANUAL
    Observations nvarchar(MAX) NULL,
    CreatedBy int NOT NULL
);

-- Tabla Clients  (NOTA: SIN columna Balance — la deuda es calculada, no almacenada)
CREATE TABLE Clients (
    ClientId int NOT NULL PRIMARY KEY IDENTITY,
    FirstName nvarchar(100) NOT NULL,
    LastName nvarchar(100) NOT NULL,
    Email nvarchar(150) NULL,
    PhoneNumber nvarchar(20) NULL,
    IsActive bit NOT NULL,
    CreatedAt datetime NULL,
    Allergies nvarchar(MAX) NULL,
    Conditions nvarchar(MAX) NULL,
    ClientPreferences nvarchar(MAX) NULL,
    InformedConsentSigned bit NOT NULL,
    ConsentStatus nvarchar(50) NULL,
    DNI nvarchar(20) NOT NULL,            -- obligatorio y único (UX_Clients_DNI)
    ConsentSignedAt datetime2 NULL,
    ConsentDocumentPath nvarchar(500) NULL,
    CreditLimit decimal(18,2) NULL        -- límite de fiado; null = sin límite
);

-- Tabla Formats
CREATE TABLE Formats (
    FormatId int NOT NULL PRIMARY KEY IDENTITY,
    Name nvarchar(50) NOT NULL,
    IsActive bit NOT NULL
);

-- -----------------------------------------------------------------------------
-- LEGACY: PaymentMethods y Payments existen en la BD pero el código NO las usa
-- (los pagos reales viven en SalePayments). Se conservan por paridad con
-- producción; pueden eliminarse en una limpieza futura.
-- -----------------------------------------------------------------------------
CREATE TABLE PaymentMethods (
    MethodId int NOT NULL PRIMARY KEY IDENTITY,
    Name nvarchar(50) NOT NULL
);

CREATE TABLE Payments (
    PaymentId int NOT NULL PRIMARY KEY IDENTITY,
    SaleId int NOT NULL,
    MethodId int NOT NULL,
    Amount decimal(18,2) NOT NULL,
    PaymentDate datetime NULL,
    ReferenceCode nvarchar(100) NULL
);

-- Tabla Products
CREATE TABLE Products (
    ProductId int NOT NULL PRIMARY KEY IDENTITY,
    CategoryId int NOT NULL,
    BrandId int NOT NULL,
    FormatId int NOT NULL,
    Name nvarchar(150) NOT NULL,
    Barcode nvarchar(50) NULL,
    SellPrice decimal(18,2) NOT NULL,
    StockQuantity int NOT NULL,
    MinStock int NOT NULL,
    ExpiryDate datetime NULL,
    IsActive bit NOT NULL,
    CostPrice decimal(18,2) NOT NULL,
    IsForSale bit NOT NULL,
    IsForInternalUse bit NOT NULL
);

-- Tabla Professionals
CREATE TABLE Professionals (
    ProfessionalId int NOT NULL PRIMARY KEY IDENTITY,
    UserId int NULL,
    FirstName nvarchar(100) NOT NULL,
    LastName nvarchar(100) NOT NULL,
    Email nvarchar(150) NOT NULL,
    PhoneNumber nvarchar(20) NOT NULL,
    Matricula nvarchar(50) NULL,
    DNI nvarchar(20) NOT NULL,
    IsActive bit NOT NULL
);

-- Tabla ProfessionalSchedules (horario laboral por día del profesional)
CREATE TABLE ProfessionalSchedules (
    ScheduleId int NOT NULL PRIMARY KEY IDENTITY,
    ProfessionalId int NOT NULL,
    DayOfWeek int NOT NULL,
    StartTime time NOT NULL,
    EndTime time NOT NULL,
    IsWorkingDay bit NOT NULL
);

-- Tabla ProfessionalServices (N:M profesional <-> servicio)
CREATE TABLE ProfessionalServices (
    ProfessionalId int NOT NULL,
    ServiceId int NOT NULL,
    PRIMARY KEY (ProfessionalId, ServiceId)
);

-- Tabla Reservations (turnos y bloqueos; IsBlock distingue)
CREATE TABLE Reservations (
    ReservationId int NOT NULL PRIMARY KEY IDENTITY,
    ClientId int NULL,
    ProfessionalId int NOT NULL,
    ServiceId int NULL,
    EndDate datetime NOT NULL,
    AgreedPrice decimal(18,2) NULL,
    Status nvarchar(20) NOT NULL,
    CreatedAt datetime NULL,
    IsBlock bit NOT NULL,
    BlockReason nvarchar(200) NULL,
    Title nvarchar(150) NULL,
    Date datetime NOT NULL,
    SaleId int NULL,
    PaymentMethod nvarchar(100) NULL,
    Observation nvarchar(MAX) NULL
);

-- Tabla Roles
CREATE TABLE Roles (
    RoleId int NOT NULL PRIMARY KEY IDENTITY,
    Name nvarchar(50) NOT NULL
);

-- Tabla SaleDetails (líneas de venta; OriginalSaleId = auto-abono a venta previa)
CREATE TABLE SaleDetails (
    DetailId int NOT NULL PRIMARY KEY IDENTITY,
    SaleId int NOT NULL,
    ProductId int NULL,
    ServiceId int NULL,
    ItemName nvarchar(200) NOT NULL,
    Quantity int NOT NULL,
    UnitPrice decimal(18,2) NOT NULL,
    SubTotal decimal(18,2) NOT NULL,
    OriginalSaleId int NULL
);

-- Tabla SalePayments (pagos reales de una venta; soporta multi-método y datos de tarjeta)
CREATE TABLE SalePayments (
    PaymentId int NOT NULL PRIMARY KEY IDENTITY,
    SaleId int NOT NULL,
    Amount decimal(18,2) NOT NULL,
    PaymentDate datetime NOT NULL,
    PaymentMethod nvarchar(50) NULL,
    UserId int NOT NULL,
    Notes nvarchar(500) NULL,
    CreatedAt datetime2 NULL,
    CardLastDigits nvarchar(4) NULL,
    Installments int NULL,
    TransferReference nvarchar(100) NULL,
    EntidadBancaria nvarchar(150) NULL,
    NumeroTransaccion nvarchar(100) NULL
);

-- Tabla Sales (cabecera de venta)
CREATE TABLE Sales (
    SaleId int NOT NULL PRIMARY KEY IDENTITY,
    SaleDate datetime NULL,
    ClientId int NULL,
    ProfessionalId int NULL,
    ReservationId int NULL,
    TotalAmount decimal(18,2) NOT NULL,
    IsInternalSale bit NOT NULL,
    Status nvarchar(20) NOT NULL,        -- PENDIENTE / PAGADO / ANULADA
    AmountPaid decimal(18,2) NULL,
    UserId int NULL,
    UsuarioNombre nvarchar(150) NULL,
    NumeroVenta nvarchar(50) NULL,
    PaymentMethod nvarchar(50) NULL,
    TicketPath nvarchar(MAX) NULL,
    Origin nvarchar(50) NULL
);

-- Tabla ServiceProducts (insumos que consume un servicio; se descuentan al completar el turno)
CREATE TABLE ServiceProducts (
    ServiceProductId int NOT NULL PRIMARY KEY IDENTITY,
    ServiceId int NOT NULL,
    ProductId int NOT NULL,
    Quantity decimal(18,2) NOT NULL
);

-- Tabla Services
CREATE TABLE Services (
    ServiceId int NOT NULL PRIMARY KEY IDENTITY,
    CategoryId int NOT NULL,
    Name nvarchar(150) NOT NULL,
    DurationMinutes int NOT NULL,
    Price decimal(18,2) NOT NULL,
    Description nvarchar(MAX) NULL,
    RequiresConsent bit NOT NULL DEFAULT 0,
    IsActive bit NOT NULL
);

-- Tabla StockMovements (kardex de inventario)
CREATE TABLE StockMovements (
    MovementId int NOT NULL PRIMARY KEY IDENTITY,
    ProductId int NOT NULL,
    UserId int NOT NULL,
    QuantityChange int NOT NULL,
    Reason nvarchar(200) NULL,
    MovementDate datetime NULL,
    StockBefore int NOT NULL,
    StockAfter int NOT NULL,
    Origin nvarchar(50) NULL,
    SaleId int NULL
);

-- Tabla Users
CREATE TABLE Users (
    UserId int NOT NULL PRIMARY KEY IDENTITY,
    RoleId int NOT NULL,
    Username nvarchar(100) NOT NULL,
    FirstName nvarchar(100) NOT NULL,
    LastName nvarchar(100) NOT NULL,
    Email nvarchar(150) NOT NULL,
    PasswordHash nvarchar(MAX) NOT NULL,  -- BCrypt
    PhoneNumber nvarchar(20) NULL,
    ResetToken nvarchar(10) NULL,
    ResetTokenExpiry datetime NULL,
    IsActive bit NOT NULL,
    CreatedAt datetime NULL,
    DNI nvarchar(20) NOT NULL            -- obligatorio y único (UX_Users_DNI)
);

-- Índices importantes
CREATE INDEX IX_Reservations_Date            ON Reservations(Date);
CREATE INDEX IX_Reservations_ProfessionalId  ON Reservations(ProfessionalId);
CREATE INDEX IX_Sales_SaleDate               ON Sales(SaleDate);
CREATE INDEX IX_SaleDetails_SaleId           ON SaleDetails(SaleId);
CREATE INDEX IX_SalePayments_SaleId          ON SalePayments(SaleId);
CREATE INDEX IX_StockMovements_ProductId     ON StockMovements(ProductId);
CREATE INDEX IX_CashRegisterSessions_UserId  ON CashRegisterSessions(UserId);
CREATE INDEX IX_CashMovements_SessionId      ON CashMovements(SessionId);
CREATE INDEX IX_ClientBalanceMovements_ClientId ON ClientBalanceMovements(ClientId);
CREATE INDEX IX_ServiceProducts_ServiceId    ON ServiceProducts(ServiceId);
CREATE UNIQUE INDEX UX_Clients_DNI           ON Clients(DNI);   -- DNI de cliente obligatorio y único
CREATE UNIQUE INDEX UX_Users_DNI             ON Users(DNI);     -- DNI de usuario obligatorio y único
CREATE UNIQUE INDEX UX_Users_Email           ON Users(Email);   -- email de usuario único

-- Nota: las claves foráneas (FK) las gestiona EF Core en la base real. Este script
-- documenta tablas, columnas y PKs; si se necesita un script con FK explícitas,
-- se puede introspeccionar sys.foreign_keys de la BD.

-- =============================================================================
-- Para una base EXISTENTE (SpaSystemDB / ESTETICA) que todavía tenga la columna
-- Balance: se confirmó que está en 0 en todos los clientes, así que es seguro
-- eliminarla (hacer backup antes, por las dudas):
--
--   ALTER TABLE Clients DROP COLUMN Balance;
-- =============================================================================
