using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Sqlite;
using LicenseCore;

namespace LicenseGeneratorUI
{
    /// <summary>
    /// Modelo para el historial de licencias generadas
    /// </summary>
    public class LicenseHistoryRecord
    {
        public int Id { get; set; }
        public string CompanyName { get; set; } = "";
        public string ContactEmail { get; set; } = "";
        public string MachineId { get; set; } = "";
        public string LicenseKey { get; set; } = "";
        public string Level { get; set; } = "";
        public string AllowedModules { get; set; } = "";
        public int MaxUsers { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = "";
        public string Notes { get; set; } = "";

        public bool IsExpired => DateTime.Now > ExpirationDate;
        public int DaysRemaining => (ExpirationDate - DateTime.Now).Days;
    }

    public class DatabaseHelper
    {
        private static readonly string DbPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "LicenseHistory.db"
        );

        private static readonly string ConnectionString = $"Data Source={DbPath}";

        /// <summary>
        /// Inicializa la base de datos y crea las tablas si no existen
        /// </summary>
        public static void InitializeDatabase()
        {
            try
            {
                using var connection = new SqliteConnection(ConnectionString);
                connection.Open();

                string createTableSql = @"
                    CREATE TABLE IF NOT EXISTS LicenseHistory (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        CompanyName TEXT NOT NULL,
                        ContactEmail TEXT,
                        MachineId TEXT NOT NULL,
                        LicenseKey TEXT NOT NULL,
                        Level TEXT NOT NULL,
                        AllowedModules TEXT NOT NULL,
                        MaxUsers INTEGER NOT NULL,
                        IssueDate TEXT NOT NULL,
                        ExpirationDate TEXT NOT NULL,
                        CreatedAt TEXT NOT NULL,
                        CreatedBy TEXT,
                        Notes TEXT
                    );

                    CREATE INDEX IF NOT EXISTS idx_company ON LicenseHistory(CompanyName);
                    CREATE INDEX IF NOT EXISTS idx_machineId ON LicenseHistory(MachineId);
                    CREATE INDEX IF NOT EXISTS idx_createdAt ON LicenseHistory(CreatedAt);
                ";

                using var command = new SqliteCommand(createTableSql, connection);
                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error inicializando base de datos: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Guarda una licencia generada en el historial
        /// </summary>
        public static void SaveLicense(LicenseInfo licenseInfo, string licenseKey, string createdBy, string notes = "")
        {
            try
            {
                using var connection = new SqliteConnection(ConnectionString);
                connection.Open();

                string insertSql = @"
                    INSERT INTO LicenseHistory 
                    (CompanyName, ContactEmail, MachineId, LicenseKey, Level, AllowedModules, 
                     MaxUsers, IssueDate, ExpirationDate, CreatedAt, CreatedBy, Notes)
                    VALUES 
                    (@CompanyName, @ContactEmail, @MachineId, @LicenseKey, @Level, @AllowedModules, 
                     @MaxUsers, @IssueDate, @ExpirationDate, @CreatedAt, @CreatedBy, @Notes)
                ";

                using var command = new SqliteCommand(insertSql, connection);
                command.Parameters.AddWithValue("@CompanyName", licenseInfo.CompanyName);
                command.Parameters.AddWithValue("@ContactEmail", licenseInfo.ContactEmail);
                command.Parameters.AddWithValue("@MachineId", licenseInfo.MachineId);
                command.Parameters.AddWithValue("@LicenseKey", licenseKey);
                command.Parameters.AddWithValue("@Level", LicenseHelper.GetLevelName(licenseInfo.Level));
                command.Parameters.AddWithValue("@AllowedModules", string.Join(", ", LicenseHelper.GetModuleNames(licenseInfo.AllowedModules)));
                command.Parameters.AddWithValue("@MaxUsers", licenseInfo.MaxUsers);
                command.Parameters.AddWithValue("@IssueDate", licenseInfo.IssueDate.ToString("yyyy-MM-dd"));
                command.Parameters.AddWithValue("@ExpirationDate", licenseInfo.ExpirationDate.ToString("yyyy-MM-dd"));
                command.Parameters.AddWithValue("@CreatedAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                command.Parameters.AddWithValue("@CreatedBy", createdBy);
                command.Parameters.AddWithValue("@Notes", notes ?? "");

                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error guardando licencia: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Obtiene todas las licencias del historial
        /// </summary>
        public static List<LicenseHistoryRecord> GetAllLicenses()
        {
            var licenses = new List<LicenseHistoryRecord>();

            try
            {
                using var connection = new SqliteConnection(ConnectionString);
                connection.Open();

                string selectSql = "SELECT * FROM LicenseHistory ORDER BY CreatedAt DESC";
                using var command = new SqliteCommand(selectSql, connection);
                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    licenses.Add(new LicenseHistoryRecord
                    {
                        Id = reader.GetInt32(0),
                        CompanyName = reader.GetString(1),
                        ContactEmail = reader.IsDBNull(2) ? "" : reader.GetString(2),
                        MachineId = reader.GetString(3),
                        LicenseKey = reader.GetString(4),
                        Level = reader.GetString(5),
                        AllowedModules = reader.GetString(6),
                        MaxUsers = reader.GetInt32(7),
                        IssueDate = DateTime.Parse(reader.GetString(8)),
                        ExpirationDate = DateTime.Parse(reader.GetString(9)),
                        CreatedAt = DateTime.Parse(reader.GetString(10)),
                        CreatedBy = reader.IsDBNull(11) ? "" : reader.GetString(11),
                        Notes = reader.IsDBNull(12) ? "" : reader.GetString(12)
                    });
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error obteniendo historial: {ex.Message}", ex);
            }

            return licenses;
        }

        /// <summary>
        /// Busca licencias por empresa
        /// </summary>
        public static List<LicenseHistoryRecord> SearchByCompany(string companyName)
        {
            var licenses = new List<LicenseHistoryRecord>();

            try
            {
                using var connection = new SqliteConnection(ConnectionString);
                connection.Open();

                string selectSql = @"
                    SELECT * FROM LicenseHistory 
                    WHERE CompanyName LIKE @search 
                    ORDER BY CreatedAt DESC
                ";

                using var command = new SqliteCommand(selectSql, connection);
                command.Parameters.AddWithValue("@search", $"%{companyName}%");
                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    licenses.Add(new LicenseHistoryRecord
                    {
                        Id = reader.GetInt32(0),
                        CompanyName = reader.GetString(1),
                        ContactEmail = reader.IsDBNull(2) ? "" : reader.GetString(2),
                        MachineId = reader.GetString(3),
                        LicenseKey = reader.GetString(4),
                        Level = reader.GetString(5),
                        AllowedModules = reader.GetString(6),
                        MaxUsers = reader.GetInt32(7),
                        IssueDate = DateTime.Parse(reader.GetString(8)),
                        ExpirationDate = DateTime.Parse(reader.GetString(9)),
                        CreatedAt = DateTime.Parse(reader.GetString(10)),
                        CreatedBy = reader.IsDBNull(11) ? "" : reader.GetString(11),
                        Notes = reader.IsDBNull(12) ? "" : reader.GetString(12)
                    });
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error buscando licencias: {ex.Message}", ex);
            }

            return licenses;
        }

        /// <summary>
        /// Obtiene estadísticas del historial
        /// </summary>
        public static (int total, int activas, int expiradas) GetStatistics()
        {
            try
            {
                using var connection = new SqliteConnection(ConnectionString);
                connection.Open();

                string sql = "SELECT COUNT(*) FROM LicenseHistory";
                using var command = new SqliteCommand(sql, connection);
                int total = Convert.ToInt32(command.ExecuteScalar());

                sql = $"SELECT COUNT(*) FROM LicenseHistory WHERE ExpirationDate >= @today";
                command.CommandText = sql;
                command.Parameters.AddWithValue("@today", DateTime.Now.ToString("yyyy-MM-dd"));
                int activas = Convert.ToInt32(command.ExecuteScalar());

                int expiradas = total - activas;

                return (total, activas, expiradas);
            }
            catch
            {
                return (0, 0, 0);
            }
        }
    }
}