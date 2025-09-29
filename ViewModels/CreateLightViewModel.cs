using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartHouse.Services;

namespace SmartHouse.ViewModels
{
    public partial class CreateLightViewModel : BaseViewModel
    {
        private readonly SupabaseService _supabaseService;

        [ObservableProperty]
        private string lightName = string.Empty;

        public CreateLightViewModel(SupabaseService supabaseService)
        {
            _supabaseService = supabaseService;
            Title = "Crear Nueva Luz";
        }

        [RelayCommand]
        async Task CreateLightAsync()
        {
            if (IsBusy) return;

            if (string.IsNullOrWhiteSpace(LightName))
            {
                await Shell.Current.DisplayAlert("Error", "Por favor ingresa un nombre para la luz", "OK");
                return;
            }

            IsBusy = true;

            try
            {
                bool success = await _supabaseService.CreateLightAsync(LightName.Trim());

                if (success)
                {
                    await Shell.Current.DisplayAlert("Éxito", "Luz creada correctamente", "OK");
                    LightName = string.Empty; // Limpiar el campo
                    
                    // Navegar de regreso a la página de administración
                    await Shell.Current.GoToAsync("//main");
                }
                else
                {
                    await Shell.Current.DisplayAlert("Error", "No se pudo crear la luz", "OK");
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
        async Task CancelAsync()
        {
            LightName = string.Empty;
            await Shell.Current.GoToAsync("//main");
        }
    }
}