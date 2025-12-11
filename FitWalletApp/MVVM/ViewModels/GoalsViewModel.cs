using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitWalletApp.MVVM.Models;
using FitWalletApp.Services;
using FitWalletApp.Converters;  
using FitWalletApp.Converters.Repositories;
using System.Collections.ObjectModel;
using System.Globalization;
using Microsoft.Maui.Controls;
using FitWalletApp.Converters.Repository;


namespace FitWalletApp.MVVM.ViewModels
{
    public partial class GoalsViewModel : BaseViewModel
    {
        private readonly IGoalRepository _goalRepository;
        private readonly ITransactionRepository _transactionRepository; // Necesario para registrar el Gasto del aporte

        [ObservableProperty]
        private ObservableCollection<Goal> _goals = new();

        // Propiedades de creación de meta (omito para brevedad)
        [ObservableProperty]
        private string _newGoalName = string.Empty;
        [ObservableProperty]
        private decimal _newGoalTargetAmount;

        // Necesitamos el saldo para la validación (se cargará en LoadGoalsAsync)
        [ObservableProperty]
        private decimal _currentAvailableBalance;

        public GoalsViewModel(IGoalRepository goalRepository, ITransactionRepository transactionRepository)
        {
            Title = "Metas de Ahorro";
            _goalRepository = goalRepository;
            _transactionRepository = transactionRepository;

            // Suscribirse a mensajes para que HomeViewModel sepa si el saldo cambió
            MessagingCenter.Subscribe<object>(this, "DataUpdated", async (sender) =>
            {
                await LoadGoalsAsync(); // Recargar metas y recalcular saldo
            });

            LoadGoalsCommand.Execute(null);
        }

        [RelayCommand]
        public async Task LoadGoalsAsync()
        {
            // Lógica de carga de metas y cálculo de CurrentAvailableBalance...
            // (Similar a la implementación anterior, usa _transactionRepository para saldo)

            IsBusy = true;
            Goals = new ObservableCollection<Goal>(await _goalRepository.GetAllGoalsAsync());

            // Recalcular saldo: (Ingresos - Gastos Totales)
            var totalIncomes = await _transactionRepository.GetTotalIncomesAsync();
            var totalExpenses = await _transactionRepository.GetTotalExpensesAsync();
            CurrentAvailableBalance = totalIncomes - totalExpenses;

            IsBusy = false;
        }

        [RelayCommand]
        private async Task ContributeToGoal(Goal goal)
        {
            // Lógica para pedir monto (prompt), omitida para brevedad...

            string amountStr = await Application.Current.MainPage.DisplayPromptAsync(
                "Aportar a Meta", "Monto a aportar:", "Aportar", "Cancelar", placeholder: "0.00", keyboard: Keyboard.Numeric);

            if (!decimal.TryParse(amountStr, out decimal amount) || amount <= 0) return;

            // 1. Validar el saldo disponible
            if (amount > CurrentAvailableBalance)
            {
                await Application.Current.MainPage.DisplayAlert("Error",
                    $"Saldo insuficiente. Disponible: {CurrentAvailableBalance:C}.", "OK");
                return;
            }

            // 2. Actualizar la Meta en la DB
            await _goalRepository.UpdateGoalProgressAsync(goal.Id, amount);

            // 3. Registrar la transacción como Gasto
            var contributionTransaction = new Transaction
            {
                Description = $"Aporte a meta: {goal.Name}",
                Amount = amount,
                Type = "Gasto",
                Date = DateTime.Now,
                Category = "Ahorro/Metas"
            };
            await _transactionRepository.SaveTransactionAsync(contributionTransaction);

            // 4. Notificación clave: El saldo cambió (por el Gasto registrado)
            MessagingCenter.Send<object>(this, "DataUpdated");

            // 5. Refrescar datos locales (lista de metas)
            await LoadGoalsAsync();

            if (goal.IsCompleted)
            {
                await Application.Current.MainPage.DisplayAlert("¡Felicidades!",
                    $"¡Has completado la meta '{goal.Name}'!", "OK");
            }
        }

        // Comando para crear meta (navega a NewGoalPage)
        [RelayCommand]
        private async Task CreateNewGoalAsync() => await Shell.Current.GoToAsync("newgoal");
        // Comando de guardado de meta se manejaría en NewGoalViewModel.cs
    }
}
