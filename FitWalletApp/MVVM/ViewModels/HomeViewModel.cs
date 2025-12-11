using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitWalletApp.MVVM.Models;
using FitWalletApp.Services;
using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;

namespace FitWalletApp.MVVM.ViewModels
{

        public partial class HomeViewModel : BaseViewModel
        {
            private readonly ITransactionRepository _transactionRepository;

            // --- Resumen Principal ---
            [ObservableProperty]
            private decimal _totalIncomes;

            [ObservableProperty]
            private decimal _totalExpenses;

            // Propiedad calculada que notifica cuando Ingresos/Gastos cambian
            public decimal AvailableBalance => TotalIncomes - TotalExpenses;
        partial void OnTotalIncomesChanged(decimal value) => OnPropertyChanged(nameof(AvailableBalance));
        partial void OnTotalExpensesChanged(decimal value) => OnPropertyChanged(nameof(AvailableBalance));


        // --- Movimientos Recientes ---
        [ObservableProperty]
            private ObservableCollection<Transaction> _recentTransactions;

            public HomeViewModel(ITransactionRepository transactionRepository)
            {
                Title = "Inicio";
                _transactionRepository = transactionRepository;

                // 1. Suscribirse a mensajes de actualización
                // Tanto RegisterViewModel (al guardar) como GoalsViewModel (al aportar)
                // deben enviar este mensaje: MessagingCenter.Send<object>(this, "DataUpdated");
                MessagingCenter.Subscribe<object>(this, "DataUpdated", async (sender) =>
                {
                    await LoadDashboardDataAsync();
                });

                // Cargar datos al inicio
                LoadDashboardDataCommand.Execute(null);
            }

            [RelayCommand]
            private async Task LoadDashboardDataAsync()
            {
                if (IsBusy) return;
                IsBusy = true;

                try
                {
                    // 1. Cargar Totales
                    TotalIncomes = await _transactionRepository.GetTotalIncomesAsync();
                    TotalExpenses = await _transactionRepository.GetTotalExpensesAsync();

                    // Notificar cambio de saldo
                    OnPropertyChanged(nameof(AvailableBalance));

                    // 2. Cargar Movimientos Recientes (ej. últimos 5)
                    var allTransactions = await _transactionRepository.GetAllTransactionsAsync();

                    RecentTransactions = new ObservableCollection<Transaction>(
                        allTransactions.Take(5)
                    );
                }
                catch (Exception ex)
                {
                    // Manejo de errores
                    Console.WriteLine($"Error loading dashboard data: {ex.Message}");
                }
                finally
                {
                    IsBusy = false;
                }
            }

            // --- Comandos de Navegación (Botones) ---
            [RelayCommand]
            private async Task GoToRegister() =>
                await Shell.Current.GoToAsync("register");

            [RelayCommand]
            private async Task GoToGoals() =>
                await Shell.Current.GoToAsync("goals");

            [RelayCommand]
            private async Task GoToReports() =>
                await Shell.Current.GoToAsync("reports");

            // Implementación de IQueryAttributable (para refrescar al regresar con '..')
            public void ApplyQueryAttributes(IDictionary<string, object> query)
            {
                // Aunque usamos MessagingCenter, esto asegura la recarga al navegar
                LoadDashboardDataCommand.Execute(null);
            }
        }
}
