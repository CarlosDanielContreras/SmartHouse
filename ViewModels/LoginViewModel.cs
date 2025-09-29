using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartHouse.Services;

namespace SmartHouse.ViewModels
{
    public partial class LoginViewModel : BaseViewModel
    {
        private readonly SupabaseService _supabaseService;

        [ObservableProperty]
        private string email = string.Empty;

        [ObservableProperty]
        private string password = string.Empty;

        [ObservableProperty]
        private bool isLoginMode = true;

        public LoginViewModel(SupabaseService supabaseService)
        {
            _supabaseService = supabaseService;
            Title = "Smart House Control";
        }

        [RelayCommand]
        async Task LoginAsync()
        {
            // Agregar debugging
            System.Diagnostics.Debug.WriteLine("LoginAsync called");
            
            if (IsBusy) return;

            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                await Shell.Current.DisplayAlert("Error", "Por favor ingresa email y contraseña", "OK");
                return;
            }

            IsBusy = true;

            try
            {
                // Por ahora, simular login exitoso para probar navegación
                await Shell.Current.DisplayAlert("Debug", "Intentando login...", "OK");
                
                bool success = IsLoginMode 
                    ? await _supabaseService.LoginAsync(Email, Password)
                    : await _supabaseService.RegisterAsync(Email, Password);

                if (success)
                {
                    await Shell.Current.GoToAsync("//main");
                }
                else
                {
                    var message = IsLoginMode ? "Error al iniciar sesión" : "Error al registrar usuario";
                    await Shell.Current.DisplayAlert("Error", message, "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        void ToggleMode()
        {
            IsLoginMode = !IsLoginMode;
            Title = IsLoginMode ? "Iniciar Sesión" : "Registrarse";
        }
    }
}