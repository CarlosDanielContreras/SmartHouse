using Supabase;
using SmartHouse.Models;
using Supabase.Gotrue;

namespace SmartHouse.Services
{
    public class SupabaseService
    {
        private readonly Supabase.Client _supabase;
        private static SupabaseService? _instance;

        private SupabaseService()
        {
            var url = "https://njjwwyogcvcswvlmlliq.supabase.co";
            var key = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im5qand3eW9nY3Zjc3d2bG1sbGlxIiwicm9sZSI6ImFub24iLCJpYXQiOjE3NTg3MzE4NzgsImV4cCI6MjA3NDMwNzg3OH0.0gjpHtpz0Du0NfbVPS-1UDfZ_H2ezB0ZkCNMzaM4CrA";

            var options = new SupabaseOptions
            {
                AutoConnectRealtime = true
            };

            _supabase = new Supabase.Client(url, key, options);
            LoggingService.Log("SupabaseService inicializado");
        }

        public static SupabaseService Instance
        {
            get
            {
                _instance ??= new SupabaseService();
                return _instance;
            }
        }

        public async Task InitializeAsync()
        {
            try
            {
                LoggingService.Log("Inicializando Supabase...");
                await _supabase.InitializeAsync();
                LoggingService.Log("Supabase inicializado correctamente");
            }
            catch (Exception ex)
            {
                LoggingService.Log("Error inicializando Supabase", ex.Message);
                throw;
            }
        }

        public async Task<bool> LoginAsync(string email, string password)
        {
            try
            {
                LoggingService.Log("Iniciando login", new { email, passwordLength = password.Length });
                
                var session = await _supabase.Auth.SignIn(email, password);
                
                LoggingService.Log("Resultado login", new { 
                    success = session?.User != null,
                    userId = session?.User?.Id,
                    userEmail = session?.User?.Email
                });
                
                return session?.User != null;
            }
            catch (Exception ex)
            {
                LoggingService.Log("Error en login", ex.Message);
                return false;
            }
        }

        public async Task<bool> RegisterAsync(string email, string password)
        {
            try
            {
                LoggingService.Log("Iniciando registro", new { email, passwordLength = password.Length });
                
                var result = await _supabase.Auth.SignUp(email, password);
                
                LoggingService.Log("Resultado registro", new { 
                    success = result?.User != null,
                    userId = result?.User?.Id,
                    userEmail = result?.User?.Email,
                    needsConfirmation = result?.User?.EmailConfirmedAt == null
                });
                
                // Si el usuario se creó exitosamente, crear el perfil
                if (result?.User != null)
                {
                    try
                    {
                        LoggingService.Log("Creando perfil de usuario", result.User.Id);
                        
                        var profile = new Profile
                        {
                            Id = result.User.Id,
                            Email = email
                            // No asignar CreatedAt - Supabase lo maneja automáticamente
                        };
                        
                        await _supabase.From<Profile>().Insert(profile);
                        LoggingService.Log("Perfil creado exitosamente");
                    }
                    catch (Exception profileEx)
                    {
                        LoggingService.Log("Error creando perfil", profileEx.Message);
                        // El usuario se creó pero falló el perfil - aún consideramos exitoso
                    }
                }
                
                return result?.User != null;
            }
            catch (Exception ex)
            {
                LoggingService.Log("Error en registro", ex.Message);
                return false;
            }
        }

        public async Task LogoutAsync()
        {
            try
            {
                LoggingService.Log("Cerrando sesión");
                await _supabase.Auth.SignOut();
                LoggingService.Log("Sesión cerrada");
            }
            catch (Exception ex)
            {
                LoggingService.Log("Error cerrando sesión", ex.Message);
            }
        }

        public bool IsUserLoggedIn()
        {
            var isLoggedIn = _supabase.Auth.CurrentUser != null;
            LoggingService.Log("Verificando login", new { isLoggedIn, userId = _supabase.Auth.CurrentUser?.Id });
            return isLoggedIn;
        }

        public string GetCurrentUserId()
        {
            var userId = _supabase.Auth.CurrentUser?.Id ?? string.Empty;
            LoggingService.Log("Obteniendo userId", userId);
            return userId;
        }

        public async Task<List<Light>> GetLightsAsync()
        {
            try
            {
                var userId = GetCurrentUserId();
                LoggingService.Log("Obteniendo luces para usuario", userId);
                
                var result = await _supabase
                    .From<Light>()
                    .Where(x => x.Owner == userId)
                    .Get();
                
                LoggingService.Log("Luces obtenidas", new { count = result.Models.Count });
                return result.Models;
            }
            catch (Exception ex)
            {
                LoggingService.Log("Error obteniendo luces", ex.Message);
                return new List<Light>();
            }
        }

        public async Task<bool> CreateLightAsync(string name)
        {
            try
            {
                var userId = GetCurrentUserId();
                LoggingService.Log("Creando luz", new { name, userId });
                
                var light = new Light
                {
                    Name = name,
                    IsOn = false,
                    Owner = userId
                };

                var result = await _supabase.From<Light>().Insert(light);
                LoggingService.Log("Luz creada", new { success = result != null });
                return result != null;
            }
            catch (Exception ex)
            {
                LoggingService.Log("Error creando luz", ex.Message);
                return false;
            }
        }

        public async Task<bool> UpdateLightStatusAsync(long lightId, bool isOn)
        {
            try
            {
                var userId = GetCurrentUserId();
                LoggingService.Log("Actualizando estado de luz", new { lightId, isOn, userId });

                // Actualizar el estado de la luz
                var result = await _supabase
                    .From<Light>()
                    .Where(x => x.Id == lightId)
                    .Set(x => x.IsOn, isOn)
                    .Update();

                LoggingService.Log("Resultado actualización luz", new { success = result.Models.Count > 0 });

                if (result.Models.Count > 0)
                {
                    // Registrar el evento - SIMPLIFICADO
                    try
                    {
                        LoggingService.Log("Insertando evento en historial", new { lightId, userId, action = isOn ? "ON" : "OFF" });
                        
                        var lightEvent = new LightEvent
                        {
                            LightId = lightId,
                            UserId = Guid.Parse(userId),
                            Action = isOn ? "ON" : "OFF"
                            // NO asignar CreatedAt - Supabase lo maneja automáticamente
                        };
                        LoggingService.Log("Datos del evento antes de insertar", new { 
                            lightId = lightEvent.LightId,
                            userId = lightEvent.UserId,
                            userIdType = lightEvent.UserId.GetType().Name,
                            action = lightEvent.Action
                        });

                        var eventResult = await _supabase.From<LightEvent>().Insert(lightEvent);
                        
                        LoggingService.Log("Resultado inserción evento", new { 
                            success = eventResult?.Models?.Count > 0,
                            eventId = eventResult?.Models?.FirstOrDefault()?.Id
                        });
                    }
                    catch (Exception eventEx)
                    {
                        LoggingService.Log("Error insertando evento", eventEx.Message);
                        // No fallar la operación principal
                    }
                    
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                LoggingService.Log("Error actualizando luz", ex.Message);
                return false;
            }
        }

        public async Task<bool> DeleteLightAsync(long lightId)
        {
            try
            {
                LoggingService.Log("Eliminando luz", lightId);

                await _supabase
                    .From<Light>()
                    .Where(x => x.Id == lightId)
                    .Delete();

                LoggingService.Log("Luz eliminada");
                return true;
            }
            catch (Exception ex)
            {
                LoggingService.Log("Error eliminando luz", ex.Message);
                return false;
            }
        }

        public async Task<List<LightEvent>> GetLightEventsAsync()
        {
            try
            {
                var userId = GetCurrentUserId();
                LoggingService.Log("Obteniendo eventos para usuario", userId);
                
                // Convertir string a Guid para la comparación
                var userGuid = Guid.Parse(userId);
                
                var result = await _supabase
                    .From<LightEvent>()
                    .Where(x => x.UserId == userGuid)  // Usar Guid aquí
                    .Order(x => x.CreatedAt, Supabase.Postgrest.Constants.Ordering.Descending)
                    .Get();

                LoggingService.Log("Eventos obtenidos", new { count = result.Models.Count });

                // Obtener nombres de las luces
                var lights = await GetLightsAsync();
                var lightDict = lights.ToDictionary(l => l.Id, l => l.Name);

                foreach (var evt in result.Models)
                {
                    if (lightDict.TryGetValue(evt.LightId, out var lightName))
                    {
                        evt.LightName = lightName;
                    }
                }

                return result.Models;
            }
            catch (Exception ex)
            {
                LoggingService.Log("Error obteniendo eventos", ex.Message);
                return new List<LightEvent>();
            }
        }
    }
}