// Services/SupabaseService.cs
using Supabase;
using ProyectoDistribuidora2025.Models;

namespace ProyectoDistribuidora2025.Services
{
    public class SupabaseService
    {
        private static SupabaseService? _instance;
        private Client? _client;

        // Configuración de Supabase - Reemplaza con tus datos
        private const string SUPABASE_URL = "https://byojcbxhdwkjehcbombr.supabase.co";
        private const string SUPABASE_KEY = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6ImJ5b2pjYnhoZHdramVoY2JvbWJyIiwicm9sZSI6ImFub24iLCJpYXQiOjE3NDgzMDUwNTQsImV4cCI6MjA2Mzg4MTA1NH0.VUmjkjVi6rItJHd0bYPbj6pGJVk3yWEB__-OboSup6w";

        private SupabaseService() { }

        public static SupabaseService Instance
        {
            get
            {
                _instance ??= new SupabaseService();
                return _instance;
            }
        }

        public async Task<Client> GetClientAsync()
        {
            if (_client == null)
            {
                var options = new SupabaseOptions
                {
                    AutoConnectRealtime = true
                };

                _client = new Client(SUPABASE_URL, SUPABASE_KEY, options);
                await _client.InitializeAsync();
            }

            return _client;
        }
    }
}