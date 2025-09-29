using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Xaml;
using SmartHouse.Services;
using SmartHouse.Views;

namespace SmartHouse
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            
            // Registrar rutas para navegación
            Routing.RegisterRoute("createlight", typeof(Views.CreateLightPage));
            
            // Determinar página inicial
            SetInitialPage();
        }

        private async void SetInitialPage()
        {
            // Inicializar Supabase
            await SupabaseService.Instance.InitializeAsync();
            
            // Verificar si hay usuario logueado
            if (SupabaseService.Instance.IsUserLoggedIn())
            {
                await GoToAsync("//main");
            }
            else
            {
                await GoToAsync("//login");
            }
        }
    }
}