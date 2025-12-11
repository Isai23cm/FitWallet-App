using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitWalletApp.Converters.Repository;
using FitWalletApp.MVVM.Models;
using FitWalletApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitWalletApp.MVVM.ViewModels
{
    public partial class NewGoalViewModel : BaseViewModel
    {
        private readonly IGoalRepository _goalRepository;

        // Propiedades para la nueva meta
        [ObservableProperty]
        private string _goalName = string.Empty;

        [ObservableProperty]
        private decimal _targetAmount;

        [ObservableProperty]
        private DateTime _deadline = DateTime.Now.AddMonths(3); // Fecha límite por defecto

        public NewGoalViewModel(IGoalRepository goalRepository)
        {
            Title = "Crear Nueva Meta";
            _goalRepository = goalRepository;
        }

        [RelayCommand]
        private async Task SaveNewGoal()
        {
            if (!ValidateGoalData())
            {
                return;
            }

            IsBusy = true;

            var newGoal = new Goal
            {
                Name = GoalName,
                TargetAmount = TargetAmount,
                CurrentProgress = 0, // Siempre inicia en cero
                Deadline = Deadline
            };

            // 1. Guardar en SQLite
            await _goalRepository.SaveGoalAsync(newGoal);

            // 2. Notificar a la aplicación (específicamente a GoalsViewModel) que la lista ha cambiado.
            MessagingCenter.Send<object>(this, "GoalsUpdated");

            // 3. Limpieza y Navegación
            await Application.Current.MainPage.DisplayAlert("Éxito", $"Meta '{GoalName}' creada.", "OK");

            // Volver a la página anterior (GoalsPage)
            await Shell.Current.GoToAsync("..");

            IsBusy = false;
        }

        private bool ValidateGoalData()
        {
            if (string.IsNullOrWhiteSpace(GoalName))
            {
                Application.Current.MainPage.DisplayAlert("Error", "El nombre de la meta es obligatorio.", "OK");
                return false;
            }
            if (TargetAmount <= 0)
            {
                Application.Current.MainPage.DisplayAlert("Error", "La cantidad objetivo debe ser mayor a cero.", "OK");
                return false;
            }
            if (Deadline <= DateTime.Now.Date)
            {
                Application.Current.MainPage.DisplayAlert("Error", "La fecha límite debe ser futura.", "OK");
                return false;
            }
            return true;
        }
    }
}
