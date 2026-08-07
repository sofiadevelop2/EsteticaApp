using CapaDeDatos;
using CapaDeDatos.Repositories;
using CapaDeNegocio;
using CapaDeNegocio.Services;
using CapaEntidad;
using CapaPresentacionUI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Configuration;

// Solución a ambigüedad User (CapaEntidad vs System.Security)
using User = CapaEntidad.User;

namespace CapaPresentacionUI
{
    static class Program
    {
        public static ServiceProvider? ServiceProvider { get; private set; }

        [STAThread]
        static void Main()
        {
            // Configuración de errores globales
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => LogAndShowError(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) => LogAndShowError(e.ExceptionObject as Exception);

            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                // 1. Configurar Servicios e Inyección de Dependencias
                var services = new ServiceCollection();
                ConfigureServices(services);
                ServiceProvider = services.BuildServiceProvider();

                // 2. INICIALIZACIÓN DE LA BASE DE DATOS Y FLUJO DE ARRANQUE
                using var scope = ServiceProvider.CreateScope();
                {
                    try
                    {
                        var provider = scope.ServiceProvider;

                        // A. Obtener Contexto efímero (de factory) y asegurar creación
                        var dbFactory = provider.GetRequiredService<IDbContextFactory<SpaContext>>();
                        using (var context = dbFactory.CreateDbContext())
                        {
                            // --- AQUÍ ESTÁ LA MAGIA QUE SOLUCIONA TU ERROR ---
                            // Esto crea los ROLES (Admin, Staff, etc.) si no existen.
                            CapaDeDatos.DbInitializer.Initialize(context);
                        }
                        // -------------------------------------------------

                        bool exitApp = false;
                        while (!exitApp)
                        {
                            User? loggedUser = null; // Inicialmente nulo
                            var usuarioService = provider.GetRequiredService<UsuarioService>();

                            // B. LÓGICA DE ARRANQUE
                            // Si NO existe ningún usuario, mostramos la pantalla de "Primer Uso" (Setup)
                            if (!usuarioService.ExisteAlgunUsuario())
                            {
                                var setupForm = provider.GetRequiredService<InitialSetupForm>();
                                if (setupForm.ShowDialog() == DialogResult.OK)
                                {
                                    loggedUser = setupForm.CreatedUser; // Autologuear al nuevo admin
                                }
                                else
                                {
                                    exitApp = true; // Si cancela el setup inicial, salir.
                                    break;
                                }
                            }

                            // C. LOGIN (si no se autologueó desde el setup)
                            while (loggedUser == null && !exitApp)
                            {
                                var loginForm = provider.GetRequiredService<frmLogin>();
                                if (loginForm.ShowDialog() == DialogResult.OK)
                                {
                                    loggedUser = loginForm.UsuarioAutenticado;
                                }
                                else
                                {
                                    exitApp = true; // El usuario cerró el login, salir de la app.
                                }
                            }

                            if (exitApp) break;

                            // D. INICIO DEL SISTEMA
                            if (loggedUser != null)
                            {
                                SesionActual.Iniciar(loggedUser);
                                
                                // Iniciar el servicio de recordatorios automáticos
                                var recordatorioService = provider.GetRequiredService<RecordatorioService>();
                                recordatorioService.Iniciar();
                                
                                // Al cerrar la app, detenerlo limpiamente
                                Application.ApplicationExit += (s, e) => recordatorioService.Detener();
                                
                                var inicioFactory = provider.GetRequiredService<Func<User, Inicio>>();
                                var mainForm = inicioFactory(loggedUser);
                                Application.Run(mainForm);
                                SesionActual.Cerrar();

                                // Si el formulario principal se cerró SIN presionar "Cerrar Sesión", salimos.
                                if (!mainForm.IsLoggingOut)
                                {
                                    exitApp = true;
                                }
                                // Si es logout, el bucle principal (while !exitApp) continuará, mostrando el login.
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error Crítico de Inicio:\n{ex.Message}\n\n{ex.InnerException?.Message}",
                                        "Error Fatal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                LogAndShowError(ex);
            }
        }

        private static void LogAndShowError(Exception? ex)
        {
            string message = ex?.Message ?? "Error desconocido";
            MessageBox.Show($"Se ha producido un error inesperado:\n\n{message}", 
                "Error del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            // --- 1. BASE DE DATOS ---
            var connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"]?.ConnectionString
                ?? "Server=.\\SQLEXPRESS;Database=SpaSystemDB;Trusted_Connection=True;TrustServerCertificate=True;";

            // DbContext efímero por operación vía factory. Todos los repos resuelven
            // IDbContextFactory<SpaContext> y crean su propio contexto por método
            // (using var ctx = _factory.CreateDbContext()), evitando contención y
            // bugs de concurrencia que tenía el viejo AddDbContext (scoped).
            services.AddDbContextFactory<SpaContext>(options =>
                options.UseSqlServer(connectionString));

            // --- 2. LOGGING ---
            services.AddLogging(builder => builder.AddDebug());

            // --- 3. CONFIGURACIÓN EMAIL ---
            var emailConfig = GetEmailConfiguration();
            services.AddScoped<EmailService>(sp => new EmailService(
                emailConfig.Host, emailConfig.Port, emailConfig.User, emailConfig.Pass, emailConfig.From,
                sp.GetRequiredService<ILogger<EmailService>>()
            ));

            // --- 4. SERVICIOS BASE ---
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<AuthService>();
            services.AddScoped<IAuditRepository, AuditRepository>();
            services.AddScoped<IAuditService, AuditService>();
            services.AddScoped<AuditService>();

            // --- 5. REPOSITORIOS (Data) ---
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<UsuarioRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<RoleRepository>();
            services.AddScoped<IClienteRepository, ClienteRepository>();
            services.AddScoped<ClienteRepository>();
            services.AddScoped<IProductoRepository, ProductoRepository>();
            services.AddScoped<ProductoRepository>();
            services.AddScoped<IReportRepository, ReportRepository>();
            services.AddScoped<CashRegisterSessionRepository>();
            services.AddScoped<CashMovementRepository>();
            services.AddScoped<ProfessionalRepository>();
            services.AddScoped<ProfessionalScheduleRepository>();
            services.AddScoped<IServicioRepository, ServicioRepository>();
            services.AddScoped<ServicioRepository>();
            services.AddScoped<ServiceProductRepository>();
            services.AddScoped<VentaRepository>();
            services.AddScoped<StockMovementRepository>();
            services.AddScoped<ICategoriaRepository, CategoriaRepository>();
            services.AddScoped<CategoriaRepository>();
            services.AddScoped<RecuperacionRepository>();
            services.AddScoped<ReservaRepository>();
            services.AddScoped<SalePaymentRepository>();

            // --- 6. SERVICIOS DE NEGOCIO (Logic) ---
            services.AddScoped<UsuarioService>();
            services.AddScoped<CashRegisterService>();
            services.AddScoped<ClienteService>();
            services.AddScoped<ProductoService>();
            services.AddScoped<ProfessionalService>();
            services.AddScoped<ProfessionalScheduleService>();
            services.AddScoped<VentaService>();
            services.AddScoped<ServicioService>();
            services.AddScoped<StockMovementService>();
            services.AddScoped<CapaDeNegocio.Services.SalePaymentService>();
            services.AddScoped<ReservationService>();
            services.AddScoped<TicketService>();
            services.AddScoped<ConsentimientoService>();
            services.AddScoped<IReportService, ReportService>();
            services.AddScoped<ReportService>();
            services.AddScoped<CapaDeNegocio.Services.PermissionService>();

            // Servicios de WhatsApp
            services.AddSingleton<WhatsAppService>();
            services.AddSingleton<RecordatorioService>();

            // Servicio de Recuperación con inyección manual compleja
            var resetUrlBase = ConfigurationManager.AppSettings["ResetPassword.BaseUrl"] ?? "http://localhost";

            services.AddScoped<RecuperacionService>(sp => new RecuperacionService(
                sp.GetRequiredService<RecuperacionRepository>(),
                (UsuarioRepository)sp.GetRequiredService<IUsuarioRepository>(),
                sp.GetRequiredService<EmailService>(),
                sp.GetRequiredService<IAuthService>(),
                resetUrlBase,
                sp.GetRequiredService<ILogger<RecuperacionService>>()
            ));

            // --- 7. FACTORIES (Para navegación y formularios dinámicos) ---

            // Factory de Navegación
            services.AddTransient<Func<Panel, INavigationService>>(sp => panel =>
                new NavigationService(sp, panel));

            // Factory de Inicio (Para pasarle el usuario logueado)
            services.AddTransient<Func<User, Inicio>>(sp => user =>
            {
                var navFactory = sp.GetRequiredService<Func<Panel, INavigationService>>();
                var cashService = sp.GetRequiredService<CashRegisterService>();
                var auditService = sp.GetRequiredService<IAuditService>();
                return new Inicio(navFactory, user, cashService, auditService);
            });

            // --- 8. FORMULARIOS (UI) ---
            // Login y Setup
            services.AddTransient<InitialSetupForm>();
            services.AddTransient<frmLogin>();
            services.AddTransient<ForgotPasswordForm>();
            services.AddTransient<ResetPasswordForm>();
            services.AddTransient<Inicio>();

            // Módulos
            services.AddTransient<frmAgenda>();
            services.AddTransient<frmClientes>();
            services.AddTransient<frmServicios>();
            services.AddTransient<frmProductos>();
            services.AddTransient<frmMovimientos>();
            services.AddTransient<frmVentaCarrito>();
            services.AddTransient<frmVentasFacturadas>();

            services.AddTransient<frmCaja>();
            services.AddTransient<frmProfesionales>();
            services.AddTransient<frmUsuarios>();
            services.AddTransient<frmNuevaReserva>();
            services.AddTransient<frmCargaCliente>();
            services.AddTransient<frmNuevoBloqueo>();
            services.AddTransient<frmHistorialCaja>();
            services.AddTransient<frmGestionAuxiliar>();
            services.AddTransient<frmAbrirCaja>();
            services.AddTransient<frmRegistrarEgreso>();
            services.AddTransient<frmRegistrarIngreso>();
            services.AddTransient<frmCierreCaja>();
            services.AddTransient<frmAuditoria>();
            services.AddTransient<frmConfiguracion>();
            services.AddTransient<frmReportes>();
            services.AddTransient<frmHistorialCliente>();
            services.AddTransient<frmHorarioProfesional>();
            services.AddTransient<frmGestionProductosAuxiliares>();
            services.AddTransient<frmGestionCategoriaServicio>();

        }

        private static (string Host, int Port, string User, string Pass, string From) GetEmailConfiguration()
        {
            var host = ConfigurationManager.AppSettings["Smtp.Host"] ?? "smtp.gmail.com";
            var portStr = ConfigurationManager.AppSettings["Smtp.Port"] ?? "587";
            if (!int.TryParse(portStr, out int port)) port = 587;
            var user = ConfigurationManager.AppSettings["Smtp.User"] ?? "tu_email@gmail.com";
            var pass = ConfigurationManager.AppSettings["Smtp.Pass"] ?? "tu_password";
            var from = ConfigurationManager.AppSettings["Smtp.From"] ?? user;
            return (host, port, user, pass, from);
        }
    }
}