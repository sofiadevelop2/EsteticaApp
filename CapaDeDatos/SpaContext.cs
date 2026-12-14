using System.Collections.Generic;
using capaEntidad;
using CapaEntidad;
using CapaEntidad.Entities;
using CapaEntidad.Enums;
using Microsoft.EntityFrameworkCore;
using CashMovement = CapaEntidad.Entities.CashMovement;
using CashRegisterSession = CapaEntidad.Entities.CashRegisterSession;
using PaymentMethodEntity = CapaEntidad.PaymentMethod; // Entidad de BD
using PaymentMethodEnum = CapaEntidad.Enums.PaymentMethod; // Enum para lógica
// Alias para evitar ambigüedad con User de Windows
using User = CapaEntidad.User;

namespace CapaDeDatos
{
    public class SpaContext : DbContext
    {
        public SpaContext(DbContextOptions<SpaContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<PasswordRecoveryToken> RecoveryTokens { get; set; }
        public DbSet<LoginAttempt> LoginAttempts { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<ClientBalanceMovement> ClientBalanceMovements { get; set; }
        public DbSet<Professional> Professionals { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Format> Formats { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<StockMovement> StockMovements { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleDetail> SaleDetails { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<PaymentMethodEntity> PaymentMethods { get; set; }
        public DbSet<CashRegisterSession> CashRegisterSessions { get; set; }
        public DbSet<CashMovement> CashMovements { get; set; }
        public DbSet<SalePayment> SalePayments { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<ProfessionalSchedule> ProfessionalSchedules { get; set; }
        public DbSet<ServiceProduct> ServiceProducts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de Decimales
            var decimalProps = new[]
            {
                (typeof(Product), "SellPrice"),
                (typeof(Service), "Price"),
                (typeof(Sale), "TotalAmount"),
                (typeof(Sale), "AmountPaid"),
                (typeof(SaleDetail), "UnitPrice"),
                (typeof(SaleDetail), "SubTotal"),
                (typeof(Payment), "Amount"),
                (typeof(CashRegisterSession), "InitialBalance"),
                (typeof(CashRegisterSession), "SystemBalance"),
                (typeof(CashRegisterSession), "OpeningBalanceReported"),
                (typeof(CashRegisterSession), "ClosingBalanceReported"),
                (typeof(CashMovement), "Amount"),
                (typeof(Reservation), "AgreedPrice"),
                (typeof(SalePayment), "Amount"), // Asegurar que SalePayment tenga decimal
                (typeof(ServiceProduct), "Quantity"),
                (typeof(Client), "CreditLimit")
            };

            foreach (var prop in decimalProps)
            {
                modelBuilder.Entity(prop.Item1)
                    .Property(prop.Item2)
                    .HasColumnType("decimal(18,2)");
            }

            // Relación Muchos a Muchos (Professional <-> Service)
            modelBuilder.Entity<Professional>()
                .HasMany(p => p.Services)
                .WithMany(s => s.Professionals)
                .UsingEntity<Dictionary<string, object>>(
                    "ProfessionalServices",
                    j => j.HasOne<Service>().WithMany().HasForeignKey("ServiceId"),
                    j => j.HasOne<Professional>().WithMany().HasForeignKey("ProfessionalId")
                );

            modelBuilder.Entity<Sale>()
                .HasOne(s => s.Client)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CashMovement>()
                .HasOne(m => m.Session)
                .WithMany(s => s.Movements)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CashRegisterSession>()
                .HasOne(s => s.User)
                .WithMany()
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CashRegisterSession>()
                .HasOne(s => s.CreatedByUser)
                .WithMany()
                .HasForeignKey(s => s.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CashRegisterSession>()
                .HasOne(s => s.ClosedByUser)
                .WithMany()
                .HasForeignKey(s => s.ClosedBy)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CashMovement>()
                .HasOne(m => m.User)
                .WithMany()
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CashMovement>()
                .HasOne(m => m.CreatedByUser)
                .WithMany()
                .HasForeignKey(m => m.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CashMovement>()
                .HasOne(m => m.CancelledByUser)
                .WithMany()
                .HasForeignKey(m => m.CancelledBy)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Client>()
                .HasIndex(c => c.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // Largos iguales a los de la BD de producción (database_schema.sql):
            // sin esto, una BD nueva crea estas columnas como nvarchar(max) y no se pueden indexar.
            modelBuilder.Entity<User>().Property(u => u.DNI).HasMaxLength(20);
            modelBuilder.Entity<User>().Property(u => u.Email).HasMaxLength(150);
            modelBuilder.Entity<Client>().Property(c => c.DNI).HasMaxLength(20);

            modelBuilder.Entity<CashRegisterSession>()
                .ToTable("CashRegisterSessions");

            modelBuilder.Entity<CashRegisterSession>()
                .Property(s => s.Status)
                .HasConversion<int>();

            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = 1, Name = "Administrador General" },
                new Role { RoleId = 2, Name = "Recepcionista" },
                new Role { RoleId = 3, Name = "Staff" }
            );
            // Opcional: Configuración para que UserId no cause conflicto si borras un usuario
            modelBuilder.Entity<AuditLog>()
                .Property(a => a.UserId)
                .IsRequired(false);

            modelBuilder.Entity<PaymentMethodEntity>().HasData(
                new PaymentMethodEntity { MethodId = 1, Name = "Efectivo" },
                new PaymentMethodEntity { MethodId = 2, Name = "Tarjeta Débito" },
                new PaymentMethodEntity { MethodId = 3, Name = "Tarjeta Crédito" },
                new PaymentMethodEntity { MethodId = 4, Name = "Transferencia" },
                new PaymentMethodEntity { MethodId = 5, Name = "Abono (Saldo a favor)" }
            );

            modelBuilder.Entity<SalePayment>()
                .Property(p => p.PaymentId)
                .ValueGeneratedOnAdd(); // Esto asegura que sea IDENTITY

            // ServiceProduct: relación Servicio ↔ Producto (consumo interno por atención)
            modelBuilder.Entity<ServiceProduct>()
                .HasIndex(sp => new { sp.ServiceId, sp.ProductId })
                .IsUnique();

            modelBuilder.Entity<ServiceProduct>()
                .HasOne(sp => sp.Service)
                .WithMany(s => s.ServiceProducts)
                .HasForeignKey(sp => sp.ServiceId)
                .OnDelete(DeleteBehavior.Cascade); // borrar el servicio limpia sus asociaciones

            modelBuilder.Entity<ServiceProduct>()
                .HasOne(sp => sp.Product)
                .WithMany()
                .HasForeignKey(sp => sp.ProductId)
                .OnDelete(DeleteBehavior.Restrict); // no permitir borrar un producto referenciado
        }
    }
}
