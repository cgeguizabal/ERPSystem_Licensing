using System;

namespace LicenseCore
{
    /// <summary>
    /// Módulos disponibles en el ERP
    /// Usa Flags para permitir combinaciones
    /// </summary>
    [Flags]
    public enum ERPModule
    {
        None = 0,
        Finanzas = 1,
        Inventario = 2,
        Administracion = 4,
        All = Finanzas | Inventario | Administracion
    }

    /// <summary>
    /// Niveles de licencia predefinidos
    /// </summary>
    public enum LicenseLevel
    {
        Trial = 1,      // 1 módulo, 2 usuarios, 30 días
        Basic = 2,      // 2 módulos, 5 usuarios
        Professional = 3, // Todos los módulos, 15 usuarios
        Enterprise = 4   // Todos los módulos, usuarios ilimitados
    }

    /// <summary>
    /// Información completa de una licencia
    /// </summary>
    public class LicenseInfo
    {
        public string CompanyName { get; set; } = "";
        public string ContactEmail { get; set; } = "";
        public LicenseLevel Level { get; set; }
        public ERPModule AllowedModules { get; set; }
        public int MaxUsers { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string MachineId { get; set; } = "";
        public bool IsActive => DateTime.Now <= ExpirationDate;
        public int DaysRemaining => (ExpirationDate - DateTime.Now).Days;
    }
}