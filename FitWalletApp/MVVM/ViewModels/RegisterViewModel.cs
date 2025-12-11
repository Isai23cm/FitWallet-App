using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitWalletApp.MVVM.Models;
using FitWalletApp.Services;
using System.Collections.ObjectModel;

namespace FitWalletApp.MVVM.ViewModels
{
    public partial class RegisterViewModel : BaseViewModel
    {
        // Se asume la existencia de ITransactionRepository
        private readonly ITransactionRepository _transactionRepository;

        // Propiedades de la Transacción (omito la definición completa, solo las necesarias para el comando)
        [ObservableProperty]
        private string _transactionType = "Gasto";
        [ObservableProperty]
        private decimal _amount;
        [ObservableProperty]
        private string _description = string.Empty;
        [ObservableProperty]
        private string _selectedCategory = string.Empty;
        [ObservableProperty]
        private DateTime _transactionDate = DateTime.Now;

        public ObservableCollection<string> TransactionTypes { get; } = new ObservableCollection<string>
        {
            "Ingreso", "Gasto"
        };
        public ObservableCollection<string> ExpenseCategories { get; } = new ObservableCollection<string>
        {
            "Comida", "Transporte", "Servicios", "Compras", "Ocio", "Otros"
        };

        public bool IsExpense => TransactionType == "Gasto";
        partial void OnTransactionTypeChanged(string value) => OnPropertyChanged(nameof(IsExpense));


        // Constructor con inyección de dependencia
        public RegisterViewModel(ITransactionRepository transactionRepository)
        {
            Title = "Registrar Transacción";
            _transactionRepository = transactionRepository;
        }

        [RelayCommand]
        private async Task SaveTransaction()
        {
            if (ValidateForm())
            {
                IsBusy = true;

                var newTransaction = new Transaction
                {
                    Description = Description,
                    Amount = Amount,
                    Type = TransactionType,
                    Date = TransactionDate,
                    Category = IsExpense ? SelectedCategory : string.Empty
                };

                // 1. Guardar en SQLite
                await _transactionRepository.SaveTransactionAsync(newTransaction);

                // 2. Notificación clave para refrescar Home y otros ViewModels
                MessagingCenter.Send<object>(this, "DataUpdated");

                // 3. Limpieza y Navegación
                ClearForm();
                await Application.Current.MainPage.DisplayAlert("Éxito", "Transacción registrada correctamente.", "OK");

                // Vuelve a la página de inicio (Home)
                await Shell.Current.GoToAsync("..");

                IsBusy = false;
            }
        }

        // Lógica de validación (omito implementación completa para brevedad)
        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(Description) || Amount <= 0 || (IsExpense && string.IsNullOrWhiteSpace(SelectedCategory)))
            {
                Application.Current.MainPage.DisplayAlert("Error", "Por favor, completa todos los campos requeridos.", "OK");
                return false;
            }
            return true;
        }

        private void ClearForm()
        {
            TransactionType = "Gasto";
            Amount = 0;
            Description = string.Empty;
            SelectedCategory = string.Empty;
            TransactionDate = DateTime.Now;
        }
    }
}
