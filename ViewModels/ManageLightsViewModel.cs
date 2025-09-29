using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartHouse.Services;
using SmartHouse.Models;
using System.Collections.ObjectModel;

namespace SmartHouse.ViewModels
{
    public partial class ManageLightsViewModel : BaseViewModel
    {
        private readonly SupabaseService _supabaseService;

        [ObservableProperty]
        private ObservableCollection<Light> lights;

        public ManageLightsViewModel(SupabaseService supabaseService)
        {
            _supabaseService = supabaseService;
            Title = "Administrar Luces";
            lights = new ObservableCollection<Light>();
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
            if (IsBusy) return;

            try
            {
                bool newStatus = !light.IsOn;
                bool success = await _supabaseService.UpdateLightStatusAsync(light.Id, newStatus);

                if (success)
                {
                    light.IsOn = newStatus;
                    var statusText = newStatus ? "encendida" : "apagada";
                    
                    MessagingCenter.Send(this, "EventsUpdated");
                    
                    await Shell.Current.DisplayAlert("Éxito", $"Luz '{light.Name}' {statusText}", "OK");
                }
                else
                {
                    await Shell.Current.DisplayAlert("Error", "No se pudo actualizar el estado de la luz", "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
            }
        }

        [RelayCommand]
        async Task DeleteLightAsync(Light light)
        {
            bool confirm = await Shell.Current.DisplayAlert(
                "Confirmar", 
                $"¿Estás seguro que deseas eliminar la luz '{light.Name}'?", 
                "Sí", 
                "No");

            if (!confirm) return;

            try
            {
                bool success = await _supabaseService.DeleteLightAsync(light.Id);

                if (success)
                {
                    Lights.Remove(light);
                    await Shell.Current.DisplayAlert("Éxito", "Luz eliminada correctamente", "OK");
                }
                else
                {
                    await Shell.Current.DisplayAlert("Error", "No se pudo eliminar la luz", "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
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
            bool confirm = await Shell.Current.DisplayAlert("Confirmar", "¿Deseas cerrar sesión?", "Sí", "No");
            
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
    }
}