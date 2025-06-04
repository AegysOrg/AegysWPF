// MainWindow.xaml.cs
using System.Windows;
using ProyectoDistribuidora2025.Models;
using ProyectoDistribuidora2025.Views;

namespace ProyectoDistribuidora2025
{
    public partial class MainWindow : Window
    {
        public Empleado? EmpleadoActual { get; set; }

        public MainWindow()
        {
            InitializeComponent();
        }

        public MainWindow(Empleado empleado) : this()
        {
            EmpleadoActual = empleado;
            CargarDatosUsuario();
        }

        private void CargarDatosUsuario()
        {
            if (EmpleadoActual != null)
            {
                lblUsuarioLogueado.Text = $"Bienvenido: {EmpleadoActual.NombreCompleto} ({EmpleadoActual.Rol?.NomRol})";
            }
        }

        private void BtnCerrarSesion_Click(object sender, RoutedEventArgs e)
        {
            var resultado = MessageBox.Show(
                "¿Está seguro que desea cerrar sesión?",
                "Confirmar",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (resultado == MessageBoxResult.Yes)
            {
                // Cerrar ventana actual
                this.Close();

                // Mostrar login nuevamente
                ((App)Application.Current).MostrarLoginDesdeMain();
            }
        }
    }
}