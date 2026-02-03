using System;
using System.IO;
using LicenseCore;

namespace MiniERP
{
    /// <summary>
    /// Gestiona la licencia del ERP en el cliente
    /// </summary>
    public static class LicenseManager
    {
        private static readonly string LICENSE_FILE = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            ".license"
        );

        private static LicenseInfo? _cachedLicense = null;

        /// <summary>
        /// Obtiene el Machine ID de esta computadora
        /// </summary>
        public static string GetMachineId()
        {
            return LicenseHelper.GetMachineId();
        }

        /// <summary>
        /// Verifica si existe una licencia válida
        /// </summary>
        public static bool IsLicenseValid(out LicenseInfo? licenseInfo, out string message)
        {
            licenseInfo = null;

            if (!File.Exists(LICENSE_FILE))
            {
                message = "No se encontró licencia instalada.\nPor favor active el software.";
                return false;
            }

            try
            {
                string licenseKey = File.ReadAllText(LICENSE_FILE);
                bool isValid = LicenseHelper.ValidateLicense(licenseKey, out licenseInfo, out message);

                if (isValid && licenseInfo != null)
                {
                    _cachedLicense = licenseInfo;
                }

                return isValid;
            }
            catch (Exception ex)
            {
                message = $"Error al leer la licencia:\n{ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Activa una nueva licencia
        /// </summary>
        public static bool ActivateLicense(string licenseKey, out LicenseInfo? licenseInfo, out string message)
        {
            bool isValid = LicenseHelper.ValidateLicense(licenseKey, out licenseInfo, out message);

            if (isValid && licenseInfo != null)
            {
                try
                {
                    File.WriteAllText(LICENSE_FILE, licenseKey.Trim());
                    _cachedLicense = licenseInfo;
                    return true;
                }
                catch (Exception ex)
                {
                    message = $"Error al guardar la licencia:\n{ex.Message}";
                    return false;
                }
            }

            return false;
        }

        /// <summary>
        /// Obtiene la licencia actual (cacheada)
        /// </summary>
        public static LicenseInfo? GetCurrentLicense()
        {
            if (_cachedLicense == null)
            {
                IsLicenseValid(out _cachedLicense, out _);
            }
            return _cachedLicense;
        }

        /// <summary>
        /// Verifica si un módulo está permitido
        /// </summary>
        public static bool IsModuleAllowed(ERPModule module)
        {
            var license = GetCurrentLicense();
            if (license == null) return false;

            return LicenseHelper.IsModuleAllowed(license.AllowedModules, module);
        }

        /// <summary>
        /// Desactiva la licencia actual
        /// </summary>
        public static bool DeactivateLicense()
        {
            try
            {
                if (File.Exists(LICENSE_FILE))
                {
                    File.Delete(LICENSE_FILE);
                }
                _cachedLicense = null;
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Verifica si la licencia está próxima a expirar
        /// </summary>
        public static bool IsLicenseExpiringSoon(out int daysRemaining)
        {
            daysRemaining = 0;
            var license = GetCurrentLicense();

            if (license == null) return false;

            daysRemaining = license.DaysRemaining;
            return daysRemaining <= 30 && daysRemaining > 0;
        }
    }
}