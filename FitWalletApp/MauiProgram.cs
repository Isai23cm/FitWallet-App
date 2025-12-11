using FitWalletApp.MVVM.Models;
using FitWalletApp.MVVM.ViewModels;
using FitWalletApp.MVVM.Views;
using FitWalletApp.MVVM.Models;
using FitWalletApp.Services;
using Microcharts.Maui;
using Microsoft.Extensions.Logging;
using Microsoft.Maui;
using Microsoft.Maui.Hosting;
using SQLite;
using FitWalletApp.Converters.Repository;
using FitWalletApp.Converters.Repositories;

namespace FitWalletApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                // Configuración base de la aplicación
                .UseMauiApp<App>()

                // 1. Inicializar Librerías Externas
                .UseMicrocharts() // Agregamos la inicialización de Microcharts

                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    // Puedes agregar otras fuentes aquí
                });

            // =======================================================
            // 2. REGISTRO DE SERVICIOS DE DATOS (Repositories y SQLite)
            // =======================================================

            // La conexión SQLite (Singleton)
            builder.Services.AddSingleton<SQLiteAsyncConnection>(s =>
            {
                // Definición de la ruta de la base de datos
                string dbPath = Path.Combine(FileSystem.AppDataDirectory, "ExpenseTracker.db3");

                // Creación de la conexión con banderas de lectura/escritura
                var db = new SQLiteAsyncConnection(dbPath,
                                                   SQLiteOpenFlags.Create |
                                                   SQLiteOpenFlags.ReadWrite |
                                                   SQLiteOpenFlags.SharedCache);

                // Creación de las tablas (Operación síncrona obligatoria al inicio)
                db.CreateTableAsync<MVVM.Models.Goal>().Wait();
                db.CreateTableAsync<MVVM.Models.Transaction>().Wait();

                return db;
            });

            // Repositorios (Singleton)
            // Usamos ITransactionRepository/IGoalRepository para desacoplar el ViewModel de la implementación de datos
            builder.Services.AddSingleton<ITransactionRepository, TransactionRepository>();
            builder.Services.AddSingleton<IGoalRepository, GoalRepository>();


            // =======================================================
            // 3. REGISTRO DE VIEWMODELS
            // =======================================================

            // ViewModels Singleton (Mantienen el estado global, ej: Home y Metas)
            builder.Services.AddSingleton<HomeViewModel>();
            builder.Services.AddSingleton<GoalsViewModel>();

            // ViewModels Transient (Se crean nuevas instancias cada vez, ej: Formularios/Reportes)
            builder.Services.AddTransient<RegisterViewModel>();
            builder.Services.AddTransient<ReportsViewModel>();
            builder.Services.AddTransient<NewGoalViewModel>();

            // Registro de ViewModels
            builder.Services.AddTransient<LoginViewModel>(); // NUEVO
            builder.Services.AddTransient<SignUpViewModel>();

            // Registro de Pages
            builder.Services.AddTransient<LoginPage>();      // NUEVO
            builder.Services.AddTransient<SignUpPage>();


            // =======================================================
            // 4. REGISTRO DE VIEWS (Páginas)
            // =======================================================

            // Todas las páginas se registran como Transient
            builder.Services.AddTransient<HomePage>();
            builder.Services.AddTransient<RegisterPage>();
            builder.Services.AddTransient<GoalsPage>();
            builder.Services.AddTransient<ReportsPage>();
            builder.Services.AddTransient<NewGoalPage>(); // Página de Creación de Metas


            // =======================================================
            // 5. FINALIZACIÓN
            // =======================================================

#if DEBUG
            builder.Logging.AddDebug();
#endif

            // Configuración final de la aplicación
            return builder.Build();
        }
    }
}
