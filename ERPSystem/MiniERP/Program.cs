using System;
using System.Windows.Forms;
using LicenseCore;

namespace MiniERP
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Verificar si existe una licencia válida
            bool hasValidLicense = LicenseManager.IsLicenseValid(out LicenseInfo? licenseInfo, out string message);

            if (!hasValidLicense)
            {
                // No hay licencia o está expirada, mostrar formulario de activación
                var activationForm = new LicenseActivationForm();
                var result = activationForm.ShowDialog();

                if (result != DialogResult.OK || !activationForm.LicenseActivated)
                {
                    // Usuario canceló o no activó correctamente
                    MessageBox.Show(
                        "No se pudo activar el software.\n" +
                        "El sistema se cerrará.",
                        "Activación Requerida",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return; // Salir de la aplicación
                }
            }

            // Licencia válida, iniciar aplicación principal
            Application.Run(new MainForm());
        }
    }
}