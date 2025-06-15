using ProyectoDistribuidora2025.Models;
using Supabase;
using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text;
using System.Windows;

namespace ProyectoDistribuidora2025.Services
{
    public class EmpleadoService
    {
        private readonly SupabaseService _supabaseService;

        public EmpleadoService()
        {
            _supabaseService = SupabaseService.Instance;
        }

        public async Task<ObservableCollection<Empleado>> GetAllEmpleadosAsync()
        {
            try
            {
                var client = await _supabaseService.GetClientAsync();
                var response = await client
                    .From<Empleado>()
                    .Get();

                var empleados = new ObservableCollection<Empleado>();

                foreach (var empleado in response.Models)
                {
                    // Obtener información del rol para cada empleado
                    var rolResponse = await client
                        .From<Rol>()
                        .Filter("idrol", Postgrest.Constants.Operator.Equals, empleado.IdRol.ToString())
                        .Get();

                    if (rolResponse.Models.Count > 0)
                    {
                        empleado.Rol = rolResponse.Models.First();
                    }

                    empleados.Add(empleado);
                }

                return empleados;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al obtener empleados: {ex.Message}");
                return new ObservableCollection<Empleado>();
            }
        }

        public async Task<List<Rol>> GetAllRolesAsync()
        {
            try
            {
                var client = await _supabaseService.GetClientAsync();
                var response = await client
                    .From<Rol>()
                    .Get();

                return response.Models.ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al obtener roles: {ex.Message}");
                return new List<Rol>();
            }
        }

        public async Task<bool> CreateEmpleadoAsync(Empleado empleado)
        {
            try
            {
                var client = await _supabaseService.GetClientAsync();

                // 1) Hash de la contraseña
                empleado.Password = HashPassword(empleado.Password!);
                empleado.Rol = null;

                // 2) Generar nuevo IdEmpleado con formato EMP### y longitud < 20
                var respIds = await client
                    .From<Empleado>()
                    .Select("idempleado")                                     // <- solo pido la columna
                    .Filter("idempleado", Postgrest.Constants.Operator.Like, "EMP%")
                    .Get();

                // Extraer el número tras el prefijo EMP
                var maxNum = respIds.Models
                    .Select(x => {
                        var id = x.IdEmpleado;
                        if (!string.IsNullOrEmpty(id)
                            && id.StartsWith("EMP")
                            && int.TryParse(id.Substring(3), out var n))
                            return n;
                        return 0;
                    })
                    .DefaultIfEmpty(0)
                    .Max();

                empleado.IdEmpleado = $"EMP{(maxNum + 1):D3}";

                // Formato: EMP + número siguiente con tres dígitos
                empleado.IdEmpleado = $"EMP{(maxNum + 1):D3}";

                // 3) Insertar
                var response = await client
                    .From<Empleado>()
                    .Insert(empleado);

                return response.Models.Count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al crear empleado: {ex.Message}",
                    "Error de Creación",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
                return false;
            }
        }


        public async Task<bool> UpdateEmpleadoAsync(Empleado empleado)
        {
            try
            {
                var client = await _supabaseService.GetClientAsync();

                // Si se está actualizando la contraseña, hacer hash
                if (!string.IsNullOrEmpty(empleado.Password))
                {
                    empleado.Password = HashPassword(empleado.Password);
                }

                await client
                    .From<Empleado>()
                    .Where(x => x.IdEmpleado == empleado.IdEmpleado)
                    .Update(empleado);

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al actualizar empleado: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteEmpleadoAsync(string idEmpleado)
        {
            try
            {
                var client = await _supabaseService.GetClientAsync();

                await client
                    .From<Empleado>()
                    .Where(x => x.IdEmpleado == idEmpleado)
                    .Delete();

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al eliminar empleado: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> ExisteEmpleadoAsync(string idEmpleado)
        {
            try
            {
                var client = await _supabaseService.GetClientAsync();
                var response = await client
                    .From<Empleado>()
                    .Filter("idempleado", Postgrest.Constants.Operator.Equals, idEmpleado)
                    .Get();

                return response.Models.Count > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al verificar existencia de empleado: {ex.Message}");
                return false;
            }
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();

                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }

                return builder.ToString();
            }
        }
    }
}
