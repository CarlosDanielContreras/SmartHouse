using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using SmartHouse.Services;
using SmartHouse.Messages;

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
                await Shell.Current.DisplayAlert("⚠️ Campo Requerido", "Por favor ingresa un nombre para la luz", "OK");
                return;
            }

            IsBusy = true;

            try
            {
                string trimmedName = LightName.Trim();
                bool success = await _supabaseService.CreateLightAsync(trimmedName);

                if (success)
                {
                    // Notificación elegante
                    await Shell.Current.DisplayAlert(
                        "✅ Luz Creada", 
                        $"La luz '{trimmedName}' se ha creado exitosamente", 
                        "OK");
                    
                    // Notificar para actualizar ambas listas
                    WeakReferenceMessenger.Default.Send(new LightsUpdatedMessage(true));
                    WeakReferenceMessenger.Default.Send(new EventsUpdatedMessage(true));
                    
                    LightName = string.Empty;
                    
                    // Navegar de regreso
                    await Shell.Current.GoToAsync("//main");
                }
                else
                {
                    await Shell.Current.DisplayAlert("❌ Error", "No se pudo crear la luz", "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("❌ Error", ex.Message, "OK");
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