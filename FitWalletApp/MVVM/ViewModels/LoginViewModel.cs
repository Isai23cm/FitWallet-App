using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitWalletApp.MVVM.ViewModels
{
    public partial class LoginViewModel : BaseViewModel
    {
        [ObservableProperty]
        private string _email = string.Empty;

        [ObservableProperty]
        private string _password = string.Empty;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        public LoginViewModel()
        {
            Title = "Iniciar Sesión";
        }

        [RelayCommand]
        private async Task LoginUser()
        {
            if (IsBusy) return;

            IsBusy = true;
            ErrorMessage = string.Empty;

            if (!Validate())
            {
                IsBusy = false;
                return;
            }

            // --- Lógica de Autenticación Simulada ---

            // Simulación de una operación de red
            await Task.Delay(2000);

            // **Validación de Credenciales Simulada:**
            if (Email.ToLower() == "test@app.com" && Password == "123456")
            {
                await Application.Current.MainPage.DisplayAlert("Éxito", "¡Inicio de sesión exitoso!", "OK");

                // Navegación al área principal de la aplicación (AppShell)
                // Usamos //home para navegar a la pestaña principal (si Home es la primera pestaña)
                await Shell.Current.GoToAsync("//home");
            }
            else
            {
                ErrorMessage = "Credenciales incorrectas. Intenta con test@app.com / 123456";
            }

            IsBusy = false;
        }

        private bool Validate()
        {
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Por favor, ingresa correo y contraseña.";
                return false;
            }

            // Validación de formato de email simple
            if (!Email.Contains("@") || !Email.Contains("."))
            {
                ErrorMessage = "Por favor, ingresa un correo electrónico válido.";
                return false;
            }

            return true;
        }

        [RelayCommand]
        private async Task GoToSignUp()
        {
            // Navegar a la página de registro
            await Shell.Current.GoToAsync("signup");
        }
    }
}
