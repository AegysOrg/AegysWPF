using Microsoft.Win32;
using ProyectoDistribuidora2025.Services;
using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;

namespace ProyectoDistribuidora2025.Views
{
    public partial class ImagenWindow : Window
    {
        private string? _origPath;
        private string? _procPath;
        public string? PublicUrl { get; private set; }

        public ImagenWindow()
        {
            InitializeComponent();
        }

        private void BtnSeleccionar_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Filter = "Imágenes|*.jpg;*.png;*.jpeg"
            };
            if (dlg.ShowDialog() != true) return;

            _origPath = dlg.FileName;
            imgPreview.Source = new BitmapImage(new Uri(_origPath));
        }

        private void BtnAplicar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_origPath)) return;

            // 1) Preparamos ruta temporal para la imagen procesada
            _procPath = Path.Combine(
                Path.GetTempPath(),
                Guid.NewGuid() + Path.GetExtension(_origPath)
            );

            // 2) Lectura de flags de filtro
            int grisFlag = chkGris.IsChecked == true ? 1 : 0;
            int blur = (int)sldBlur.Value;

            // 3) Ruta absoluta al script copiado en bin\Debug\net8.0-windows\
            string scriptPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "process_image.py"
            );

            // 4) Preparamos y lanzamos el proceso Python
            var psi = new ProcessStartInfo("python",
                $"\"{scriptPath}\" \"{_origPath}\" \"{_procPath}\" {grisFlag} {blur}")
            {
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };

            using var proc = Process.Start(psi);
            proc?.WaitForExit();

            // 5) Revisamos si salió bien
            if (proc?.ExitCode == 0 && File.Exists(_procPath))
            {
                imgPreview.Source = new BitmapImage(new Uri(_procPath));
            }
            else
            {
                var err = proc?.StandardError.ReadToEnd();
                MessageBox.Show("Falló el procesamiento:\n" + err,
                                "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_procPath))
            {
                MessageBox.Show("Primero aplica un filtro.", "Atención",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 1) obtiene cliente y storage
            var client = await SupabaseService.Instance.GetClientAsync();
            var storage = client.Storage;

            // 2) construye la key remota
            var key = $"productos/images/{Path.GetFileName(_procPath)}";

            // 3) SUBIDA: primero la ruta local (_procPath), luego la key
            await storage
                  .From("imgproductos")
                  .Upload(_procPath, key);

            // 4) obtiene URL pública
            PublicUrl = storage
                        .From("imgproductos")
                        .GetPublicUrl(key);

            MessageBox.Show("Imagen subida correctamente.", "Éxito",
                            MessageBoxButton.OK, MessageBoxImage.Information);

            this.DialogResult = true;
            this.Close();
        }
    }
}
