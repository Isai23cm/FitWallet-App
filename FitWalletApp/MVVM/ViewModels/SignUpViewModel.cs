using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;

namespace FitWalletApp.MVVM.ViewModels
{
    public partial class SignUpViewModel : BaseViewModel
    {
        [ObservableProperty]
        private string _email = string.Empty;

        [ObservableProperty]
        private string _password = string.Empty;

        [ObservableProperty]
        private string _confirmPassword = string.Empty;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        public SignUpViewModel()
        {
            Title = "Crear Cuenta";
        }

        [RelayCommand]
        private async Task RegisterUser()
        {
            if (IsBusy) return;

            IsBusy = true;
            ErrorMessage = string.Empty;

            if (!Validate())
            {
                IsBusy = false;
                return;
            }

            // --- Lógica de Registro Simulada ---

            // Aquí se llamaría a un servicio de autenticación (Firebase, API, etc.)

            // Simulación de una operación de red
            await Task.Delay(2000);

            // Simulación de registro exitoso
            await Application.Current.MainPage.DisplayAlert("Éxito", "¡Cuenta creada con éxito! Serás redirigido.", "OK");

            // Navegar a la página de inicio o login (asumiendo que 'login' es la ruta anterior)
            // await Shell.Current.GoToAsync("//home"); 

            IsBusy = false;
        }

        private bool Validate()
        {
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password) || string.IsNullOrWhiteSpace(ConfirmPassword))
            {
                ErrorMessage = "Todos los campos son obligatorios.";
                return false;
            }

            if (Password.Length < 6)
            {
                ErrorMessage = "La contraseña debe tener al menos 6 caracteres.";
                return false;
            }

            if (Password != ConfirmPassword)
            {
                ErrorMessage = "Las contraseñas no coinciden.";
                return false;
            }

            // Validación de formato de email simple (se recomienda usar Regex para producción)
            if (!Email.Contains("@") || !Email.Contains("."))
            {
                ErrorMessage = "Por favor, ingresa un correo electrónico válido.";
                return false;
            }

            return true;
        }

        [RelayCommand]
        private async Task GoToLogin()
        {
            // Navegar a la página de login
            await Shell.Current.GoToAsync("..");
        }
    }
}
