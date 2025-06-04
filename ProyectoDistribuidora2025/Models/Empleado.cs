// Models/Empleado.cs
using System.ComponentModel.DataAnnotations;
using Postgrest.Attributes;
using Postgrest.Models;

namespace ProyectoDistribuidora2025.Models
{
    [Table("empleado")]
    public class Empleado : BaseModel
    {
        [PrimaryKey("idempleado")]
        public string? IdEmpleado { get; set; }

        [Column("nombrecompleto")]
        public string? NombreCompleto { get; set; }

        [Column("usuario")]
        public string? Usuario { get; set; }

        [Column("password")]
        public string? Password { get; set; }

        [Column("estado")]
        public string? Estado { get; set; }

        [Column("telefono")]
        public string? Telefono { get; set; }

        [Column("email")]
        public string? Email { get; set; }

        [Column("idrol")]
        public int IdRol { get; set; }

        // Propiedad de navegación
        public Rol? Rol { get; set; }
    }
}