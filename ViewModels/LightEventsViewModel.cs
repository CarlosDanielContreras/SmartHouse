using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using SmartHouse.Services;
using SmartHouse.Models;
using SmartHouse.Messages;
using System.Collections.ObjectModel;

namespace SmartHouse.ViewModels
{
    public partial class LightEventsViewModel : BaseViewModel, IRecipient<EventsUpdatedMessage>
    {
        private readonly SupabaseService _supabaseService;

        [ObservableProperty]
        private ObservableCollection<LightEvent> events;

        public LightEventsViewModel(SupabaseService supabaseService)
        {
            _supabaseService = supabaseService;
            Title = "Historial de Movimientos";
            events = new ObservableCollection<LightEvent>();
            
            // Registrarse para recibir mensajes
            WeakReferenceMessenger.Default.Register(this);
        }

        // Manejar el mensaje cuando se actualicen los eventos
        public void Receive(EventsUpdatedMessage message)
        {
            // Recargar los eventos cuando se reciba el mensaje
            MainThread.BeginInvokeOnMainThread(async () =>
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

        // Limpiar cuando se destruya el ViewModel
        ~LightEventsViewModel()
        {
            WeakReferenceMessenger.Default.Unregister<EventsUpdatedMessage>(this);
        }
    }
}