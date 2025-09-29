using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using SmartHouse.Services;
using SmartHouse.Models;
using SmartHouse.Messages;
using System.Collections.ObjectModel;

namespace SmartHouse.ViewModels
{
    public partial class ManageLightsViewModel : BaseViewModel, IRecipient<LightsUpdatedMessage>
    {
        private readonly SupabaseService _supabaseService;

        [ObservableProperty]
        private ObservableCollection<Light> lights;

        public ManageLightsViewModel(SupabaseService supabaseService)
        {
            _supabaseService = supabaseService;
            Title = "Administrar Luces";
            lights = new ObservableCollection<Light>();
            
            // Registrarse para recibir mensajes de actualización
            WeakReferenceMessenger.Default.Register(this);
        }

        // Recibir mensaje cuando se actualicen las luces
        public void Receive(LightsUpdatedMessage message)
        {
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                await LoadLightsAsync();
            });
        }

        [RelayCommand]
        async Task LoadLightsAsync()
        {
            if (IsBusy) return;

            IsBusy = true;

            try
            {
                var lightsList = await _supabaseService.GetLightsAsync();
                
                Lights.Clear();
                foreach (var light in lightsList)
                {
                    Lights.Add(light);
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Error al cargar las luces: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        async Task ToggleLightAsync(Light light)
        {
            if (IsBusy || light == null) return;

            // Guardar el estado actual por si falla
            bool originalStatus = light.IsOn;
            bool newStatus = !light.IsOn;
            string lightName = light.Name;

            try
            {
                // Actualizar inmediatamente la UI
                light.IsOn = newStatus;

                // Actualizar en la base de datos
                bool success = await _supabaseService.UpdateLightStatusAsync(light.Id, newStatus);

                if (success)
                {
                    // Notificar al historial
                    WeakReferenceMessenger.Default.Send(new EventsUpdatedMessage(true));
                    
                    // Mostrar notificación elegante
                    var statusIcon = newStatus ? "✅" : "❌";
                    var statusText = newStatus ? "ENCENDIDA" : "APAGADA";
                    
                    // Notificación mejorada
                    await Shell.Current.DisplayAlert(
                        $"💡 Estado Actualizado {statusIcon}", 
                        $"{lightName}\nEstado: {statusText}", 
                        "OK");
                    
                    // Pequeña animación/delay para que se vea el cambio
                    await Task.Delay(300);
                }
                else
                {
                    // Revertir el cambio si falló
                    light.IsOn = originalStatus;
                    await Shell.Current.DisplayAlert("❌ Error", "No se pudo actualizar el estado de la luz", "OK");
                }
            }
            catch (Exception ex)
            {
                // Revertir el cambio si hubo una excepción
                light.IsOn = originalStatus;
                await Shell.Current.DisplayAlert("❌ Error", ex.Message, "OK");
            }
        }

        [RelayCommand]
        async Task DeleteLightAsync(Light light)
        {
            bool confirm = await Shell.Current.DisplayAlert(
                "⚠️ Confirmar Eliminación", 
                $"¿Estás seguro que deseas eliminar la luz '{light.Name}'?", 
                "Sí, eliminar", 
                "Cancelar");

            if (!confirm) return;

            try
            {
                bool success = await _supabaseService.DeleteLightAsync(light.Id);

                if (success)
                {
                    Lights.Remove(light);
                    
                    // Notificar al historial
                    WeakReferenceMessenger.Default.Send(new EventsUpdatedMessage(true));
                    
                    await Shell.Current.DisplayAlert(
                        "✅ Eliminada", 
                        $"La luz '{light.Name}' ha sido eliminada correctamente", 
                        "OK");
                }
                else
                {
                    await Shell.Current.DisplayAlert("❌ Error", "No se pudo eliminar la luz", "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("❌ Error", ex.Message, "OK");
            }
        }

        [RelayCommand]
        async Task CreateNewLightAsync()
        {
            await Shell.Current.GoToAsync("createlight");
        }

        [RelayCommand]
        async Task LogoutAsync()
        {
            bool confirm = await Shell.Current.DisplayAlert(
                "👋 Cerrar Sesión", 
                "¿Deseas cerrar tu sesión actual?", 
                "Sí, cerrar", 
                "Cancelar");
            
            if (confirm)
            {
                await _supabaseService.LogoutAsync();
                await Shell.Current.GoToAsync("//login");
            }
        }

        public async Task InitializeAsync()
        {
            await LoadLightsAsync();
        }

        // Limpiar cuando se destruya el ViewModel
        ~ManageLightsViewModel()
        {
            WeakReferenceMessenger.Default.Unregister<LightsUpdatedMessage>(this);
        }
    }
}