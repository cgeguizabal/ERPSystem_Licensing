using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Security.Cryptography;
using System.Text;

namespace LicenseCore
{
    public class LicenseHelper
    {
        // ⚠️ CAMBIA ESTO - Debe ser único para tu ERP
        private const string SECRET_KEY = "MiniERP$2026!SecretKey#YourCompany@XYZ";
        private const int KEY_VERSION = 1; // Para futuras actualizaciones

        /// <summary>
        /// Obtiene un ID único de la máquina basado en hardware
        /// </summary>
        public static string GetMachineId()
        {
            try
            {
                string cpuId = GetCpuId();
                string motherboardId = GetMotherboardId();
                string combined = $"{cpuId}-{motherboardId}";

                using (var sha256 = SHA256.Create())
                {
                    byte[] hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(combined));
                    return BitConverter.ToString(hash).Replace("-", "").Substring(0, 32);
                }
            }
            catch
            {
                // Fallback
                string fallback = $"{Environment.MachineName}-{Environment.UserDomainName}";
                using (var sha256 = SHA256.Create())
                {
                    byte[] hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(fallback));
                    return BitConverter.ToString(hash).Replace("-", "").Substring(0, 32);
                }
            }
        }

        private static string GetCpuId()
        {
            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT ProcessorId FROM Win32_Processor");
                foreach (ManagementObject obj in searcher.Get())
                {
                    return obj["ProcessorId"]?.ToString() ?? "";
                }
            }
            catch { }
            return Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER") ?? "CPU-UNKNOWN";
        }

        private static string GetMotherboardId()
        {
            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT SerialNumber FROM Win32_BaseBoard");
                foreach (ManagementObject obj in searcher.Get())
                {
                    string? serial = obj["SerialNumber"]?.ToString();
                    if (!string.IsNullOrWhiteSpace(serial) && serial != "None")
                        return serial;
                }
            }
            catch { }
            return Environment.MachineName;
        }

        /// <summary>
        /// Genera una licencia para el ERP
        /// </summary>
        public static string GenerateLicense(LicenseInfo licenseInfo)
        {
            // Formato: VERSION|MachineID|Company|Email|Level|Modules|MaxUsers|IssueDate|ExpirationDate|Signature
            string issueDate = licenseInfo.IssueDate.ToString("yyyy-MM-dd");
            string expirationDate = licenseInfo.ExpirationDate.ToString("yyyy-MM-dd");

            string data = string.Join("|",
                KEY_VERSION,
                licenseInfo.MachineId,
                licenseInfo.CompanyName,
                licenseInfo.ContactEmail,
                (int)licenseInfo.Level,
                (int)licenseInfo.AllowedModules,
                licenseInfo.MaxUsers,
                issueDate,
                expirationDate
            );

            string signature = CreateSignature(data, licenseInfo.MachineId);
            string fullLicense = $"{data}|{signature}";

            return Convert.ToBase64String(Encoding.UTF8.GetBytes(fullLicense));
        }

        /// <summary>
        /// Valida una licencia
        /// </summary>
        public static bool ValidateLicense(string licenseKey, out LicenseInfo? licenseInfo, out string message)
        {
            licenseInfo = null;

            try
            {
                string decoded = Encoding.UTF8.GetString(Convert.FromBase64String(licenseKey.Trim()));
                string[] parts = decoded.Split('|');

                if (parts.Length != 10)
                {
                    message = "Formato de licencia inválido.";
                    return false;
                }

                int version = int.Parse(parts[0]);
                if (version != KEY_VERSION)
                {
                    message = "Versión de licencia no compatible.";
                    return false;
                }

                string licensedMachineId = parts[1];
                string companyName = parts[2];
                string contactEmail = parts[3];
                int levelInt = int.Parse(parts[4]);
                int modulesInt = int.Parse(parts[5]);
                int maxUsers = int.Parse(parts[6]);
                string issueDateStr = parts[7];
                string expirationDateStr = parts[8];
                string signature = parts[9];

                // Verificar Machine ID
                string currentMachineId = GetMachineId();
                if (licensedMachineId != currentMachineId)
                {
                    message = "Esta licencia no es válida para esta computadora.\n" +
                             $"Machine ID esperado: {licensedMachineId}\n" +
                             $"Machine ID actual: {currentMachineId}";
                    return false;
                }

                // Verificar firma
                string data = string.Join("|", parts.Take(9));
                string expectedSignature = CreateSignature(data, licensedMachineId);

                if (signature != expectedSignature)
                {
                    message = "Licencia inválida - firma no coincide.";
                    return false;
                }

                // Verificar fecha
                DateTime issueDate = DateTime.Parse(issueDateStr);
                DateTime expirationDate = DateTime.Parse(expirationDateStr);

                if (DateTime.Now > expirationDate)
                {
                    message = $"Licencia expiró el {expirationDate:dd/MM/yyyy}.\n" +
                             "Contacte a su proveedor para renovar.";
                    return false;
                }

                // Construir LicenseInfo
                licenseInfo = new LicenseInfo
                {
                    CompanyName = companyName,
                    ContactEmail = contactEmail,
                    Level = (LicenseLevel)levelInt,
                    AllowedModules = (ERPModule)modulesInt,
                    MaxUsers = maxUsers,
                    IssueDate = issueDate,
                    ExpirationDate = expirationDate,
                    MachineId = licensedMachineId
                };

                var modules = GetModuleNames(licenseInfo.AllowedModules);
                message = $"✓ Licencia válida\n" +
                         $"Empresa: {companyName}\n" +
                         $"Nivel: {GetLevelName(licenseInfo.Level)}\n" +
                         $"Módulos: {string.Join(", ", modules)}\n" +
                         $"Usuarios: {maxUsers}\n" +
                         $"Expira: {expirationDate:dd/MM/yyyy} ({licenseInfo.DaysRemaining} días restantes)";

                return true;
            }
            catch (Exception ex)
            {
                message = $"Error al validar licencia: {ex.Message}";
                return false;
            }
        }

        private static string CreateSignature(string data, string machineId)
        {
            string combinedKey = $"{SECRET_KEY}-{machineId}-{KEY_VERSION}";
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(combinedKey));
            byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
            return Convert.ToBase64String(hash);
        }

        /// <summary>
        /// Verifica si un módulo específico está permitido
        /// </summary>
        public static bool IsModuleAllowed(ERPModule allowedModules, ERPModule moduleToCheck)
        {
            return (allowedModules & moduleToCheck) == moduleToCheck;
        }

        /// <summary>
        /// Obtiene los nombres de los módulos permitidos
        /// </summary>
        public static List<string> GetModuleNames(ERPModule modules)
        {
            var names = new List<string>();

            if ((modules & ERPModule.Finanzas) == ERPModule.Finanzas)
                names.Add("Finanzas");
            if ((modules & ERPModule.Inventario) == ERPModule.Inventario)
                names.Add("Inventario");
            if ((modules & ERPModule.Administracion) == ERPModule.Administracion)
                names.Add("Administración");

            return names;
        }

        /// <summary>
        /// Obtiene el nombre del nivel de licencia
        /// </summary>
        public static string GetLevelName(LicenseLevel level)
        {
            return level switch
            {
                LicenseLevel.Trial => "Trial (Prueba)",
                LicenseLevel.Basic => "Básica",
                LicenseLevel.Professional => "Professional",
                LicenseLevel.Enterprise => "Enterprise",
                _ => "Desconocido"
            };
        }

        /// <summary>
        /// Obtiene la configuración predeterminada para un nivel
        /// </summary>
        public static (ERPModule modules, int maxUsers, int days) GetDefaultsForLevel(LicenseLevel level)
        {
            return level switch
            {
                LicenseLevel.Trial => (ERPModule.Finanzas, 2, 30),
                LicenseLevel.Basic => (ERPModule.Finanzas | ERPModule.Inventario, 5, 365),
                LicenseLevel.Professional => (ERPModule.All, 15, 365),
                LicenseLevel.Enterprise => (ERPModule.All, 9999, 365),
                _ => (ERPModule.None, 1, 30)
            };
        }
    }
}