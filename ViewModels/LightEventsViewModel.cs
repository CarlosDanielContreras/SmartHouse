using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartHouse.Services;
using SmartHouse.Models;
using System.Collections.ObjectModel;

namespace SmartHouse.ViewModels
{
    public partial class LightEventsViewModel : BaseViewModel
    {
        protected async void OnAppearing()
        {
            await InitializeAsync(); // Esto debería recargar los eventos
        }
        private readonly SupabaseService _supabaseService;

        [ObservableProperty]
        private ObservableCollection<LightEvent> events;

        public LightEventsViewModel(SupabaseService supabaseService)
        {
            _supabaseService = supabaseService;
            Title = "Historial de Movimientos";
            events = new ObservableCollection<LightEvent>();
            
            // Suscribirse a actualizaciones de eventos
            MessagingCenter.Subscribe<ManageLightsViewModel>(this, "EventsUpdated", async (sender) =>
            {
                await LoadEventsAsync();
            });
        }

        [RelayCommand]
        async Task LoadEventsAsync()
        {
            if (IsBusy) return;

            IsBusy = true;

            try
            {
                var eventsList = await _supabaseService.GetLightEventsAsync();
                
                Events.Clear();
                foreach (var evt in eventsList)
                {
                    Events.Add(evt);
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Error al cargar el historial: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        async Task RefreshEventsAsync()
        {
            await LoadEventsAsync();
        }

        public async Task InitializeAsync()
        {
            await LoadEventsAsync();
        }
    }
}