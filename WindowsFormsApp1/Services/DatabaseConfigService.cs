using System;
using System.Data.Entity.Core.EntityClient;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Xml.Linq;

namespace WindowsFormsApp1.Services
{
    /// <summary>
    /// Paramètres de connexion SQL Server chargés depuis database-config.xml.
    /// </summary>
    public sealed class DatabaseConfig
    {
        public string Server { get; set; } = "localhost";
        public string Port { get; set; } = string.Empty;
        public string Database { get; set; } = "TOKEN_GEN_DB";
        public bool IntegratedSecurity { get; set; } = true;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool TrustServerCertificate { get; set; } = true;
        public int ConnectTimeout { get; set; } = 15;

        public string GetEffectiveDataSource()
        {
            var server = (Server ?? string.Empty).Trim();
            if (server.Length == 0)
            {
                server = "localhost";
            }

            var port = (Port ?? string.Empty).Trim();
            if (port.Length > 0 && server.IndexOf(',') < 0 && server.IndexOf('\\') < 0)
            {
                return server + "," + port;
            }

            return server;
        }

        public string GetDisplayEndpoint()
        {
            var db = string.IsNullOrWhiteSpace(Database) ? "TOKEN_GEN_DB" : Database.Trim();
            return GetEffectiveDataSource() + " / " + db;
        }
    }

    /// <summary>
    /// Résultat d'un test de connexion SQL Server.
    /// </summary>
    public sealed class DatabaseConnectionTestResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string ServerVersion { get; set; }
    }

    /// <summary>
    /// Gère la lecture, l'écriture et la construction des chaînes de connexion SQL Server
    /// et Entity Framework à partir du fichier XML client-serveur (database-config.xml).
    /// </summary>
    public static class DatabaseConfigService
    {
        public const string ConfigFileName = "database-config.xml";
        private const string ProgramDataSubFolder = "TokenGeneratorQRCode";
        private const string EntityMetadata = "res://*/Model1.csdl|res://*/Model1.ssdl|res://*/Model1.msl";

        /// <summary>
        /// Emplacement principal du fichier XML (dans le dossier d'installation de l'application).
        /// </summary>
        public static string AppDirectoryConfigPath
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ConfigFileName); }
        }

        /// <summary>
        /// Emplacement alternatif dans ProgramData (utilisé en repli si le dossier
        /// d'installation est protégé en écriture).
        /// </summary>
        public static string ProgramDataConfigPath
        {
            get
            {
                var programData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
                return Path.Combine(programData, ProgramDataSubFolder, ConfigFileName);
            }
        }

        /// <summary>
        /// Retourne le chemin du fichier XML actuellement actif.
        /// Priorité : ProgramData (si présent) puis dossier de l'exécutable.
        /// </summary>
        public static string GetActiveConfigPath()
        {
            if (File.Exists(ProgramDataConfigPath))
            {
                return ProgramDataConfigPath;
            }

            return AppDirectoryConfigPath;
        }

        /// <summary>
        /// Charge la configuration depuis le fichier XML actif, ou retourne les valeurs par défaut.
        /// </summary>
        public static DatabaseConfig Load()
        {
            var path = GetActiveConfigPath();
            if (!File.Exists(path))
            {
                return new DatabaseConfig();
            }

            try
            {
                var doc = XDocument.Load(path);
                var root = doc.Root;
                if (root == null)
                {
                    return new DatabaseConfig();
                }

                return new DatabaseConfig
                {
                    Server = ReadString(root, "Server", "localhost"),
                    Port = ReadString(root, "Port", string.Empty),
                    Database = ReadString(root, "Database", "TOKEN_GEN_DB"),
                    IntegratedSecurity = ReadBool(root, "IntegratedSecurity", true),
                    Username = ReadString(root, "Username", string.Empty),
                    Password = ReadString(root, "Password", string.Empty),
                    TrustServerCertificate = ReadBool(root, "TrustServerCertificate", true),
                    ConnectTimeout = ReadInt(root, "ConnectTimeout", 15, 3, 120)
                };
            }
            catch
            {
                return new DatabaseConfig();
            }
        }

        /// <summary>
        /// Enregistre la configuration dans le fichier XML client-serveur et retourne le chemin écrit.
        /// </summary>
        public static string Save(DatabaseConfig config)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }

            var xml = BuildXmlDocument(config);
            var targetPath = GetActiveConfigPath();

            try
            {
                WriteXmlFile(targetPath, xml);
                return targetPath;
            }
            catch (UnauthorizedAccessException)
            {
                // Si Program Files n'est pas accessible en écriture, basculer sur ProgramData.
                var fallbackPath = ProgramDataConfigPath;
                WriteXmlFile(fallbackPath, xml);
                return fallbackPath;
            }
        }

        /// <summary>
        /// Construit la chaîne de connexion SQL Server (System.Data.SqlClient) active.
        /// </summary>
        public static string GetSqlConnectionString()
        {
            return BuildSqlConnectionString(Load());
        }

        /// <summary>
        /// Construit la chaîne de connexion SQL Server pour une configuration donnée.
        /// </summary>
        public static string BuildSqlConnectionString(DatabaseConfig config)
        {
            if (config == null)
            {
                config = new DatabaseConfig();
            }

            var builder = new SqlConnectionStringBuilder
            {
                DataSource = config.GetEffectiveDataSource(),
                InitialCatalog = string.IsNullOrWhiteSpace(config.Database) ? "TOKEN_GEN_DB" : config.Database.Trim(),
                IntegratedSecurity = config.IntegratedSecurity,
                TrustServerCertificate = config.TrustServerCertificate,
                MultipleActiveResultSets = true,
                ConnectTimeout = config.ConnectTimeout > 0 ? config.ConnectTimeout : 15,
                ApplicationName = "TokenGeneratorQRCode"
            };

            if (!config.IntegratedSecurity)
            {
                builder.UserID = (config.Username ?? string.Empty).Trim();
                builder.Password = config.Password ?? string.Empty;
            }

            return builder.ConnectionString;
        }

        /// <summary>
        /// Construit la chaîne de connexion Entity Framework (EntityClient) active.
        /// </summary>
        public static string GetEntityConnectionString()
        {
            return BuildEntityConnectionString(Load());
        }

        /// <summary>
        /// Construit la chaîne de connexion Entity Framework pour une configuration donnée.
        /// </summary>
        public static string BuildEntityConnectionString(DatabaseConfig config)
        {
            var entityBuilder = new EntityConnectionStringBuilder
            {
                Metadata = EntityMetadata,
                Provider = "System.Data.SqlClient",
                ProviderConnectionString = BuildSqlConnectionString(config)
            };

            return entityBuilder.ConnectionString;
        }

        /// <summary>
        /// Teste la connexion au serveur SQL avec les paramètres fournis.
        /// </summary>
        public static DatabaseConnectionTestResult TestConnection(DatabaseConfig config)
        {
            try
            {
                var connStr = BuildSqlConnectionString(config);
                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    var version = conn.ServerVersion;
                    return new DatabaseConnectionTestResult
                    {
                        Success = true,
                        ServerVersion = version,
                        Message = string.Format(
                            "Connexion réussie au serveur {0} (SQL Server {1}).",
                            config.GetDisplayEndpoint(),
                            version)
                    };
                }
            }
            catch (Exception ex)
            {
                return new DatabaseConnectionTestResult
                {
                    Success = false,
                    Message = "Échec de connexion : " + ex.Message
                };
            }
        }

        private static XDocument BuildXmlDocument(DatabaseConfig config)
        {
            var comment = new XComment(
                Environment.NewLine
                + "  Configuration de connexion SQL Server (mode local ou client-serveur)." + Environment.NewLine
                + "  Renseignez l'adresse IP du serveur dans <Server> (ex. 192.168.1.10 ou 192.168.1.10\\SQLEXPRESS)." + Environment.NewLine
                + "  Pour l'authentification SQL Server sur le réseau, mettez <IntegratedSecurity>false</IntegratedSecurity>." + Environment.NewLine);

            return new XDocument(
                new XDeclaration("1.0", "utf-8", null),
                comment,
                new XElement("DatabaseConfig",
                    new XElement("Server", (config.Server ?? "localhost").Trim()),
                    new XElement("Port", (config.Port ?? string.Empty).Trim()),
                    new XElement("Database", string.IsNullOrWhiteSpace(config.Database) ? "TOKEN_GEN_DB" : config.Database.Trim()),
                    new XElement("IntegratedSecurity", config.IntegratedSecurity ? "true" : "false"),
                    new XElement("Username", config.IntegratedSecurity ? string.Empty : (config.Username ?? string.Empty).Trim()),
                    new XElement("Password", config.IntegratedSecurity ? string.Empty : (config.Password ?? string.Empty)),
                    new XElement("TrustServerCertificate", config.TrustServerCertificate ? "true" : "false"),
                    new XElement("ConnectTimeout", config.ConnectTimeout > 0 ? config.ConnectTimeout : 15)));
        }

        private static void WriteXmlFile(string path, XDocument document)
        {
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            using (var writer = new StreamWriter(path, false, new UTF8Encoding(false)))
            {
                document.Save(writer);
            }
        }

        private static string ReadString(XElement root, string name, string defaultValue)
        {
            var element = root.Element(name);
            if (element == null)
            {
                return defaultValue;
            }

            return (element.Value ?? string.Empty).Trim();
        }

        private static bool ReadBool(XElement root, string name, bool defaultValue)
        {
            var raw = ReadString(root, name, string.Empty);
            bool parsed;
            return bool.TryParse(raw, out parsed) ? parsed : defaultValue;
        }

        private static int ReadInt(XElement root, string name, int defaultValue, int min, int max)
        {
            var raw = ReadString(root, name, string.Empty);
            int parsed;
            if (int.TryParse(raw, out parsed) && parsed >= min && parsed <= max)
            {
                return parsed;
            }

            return defaultValue;
        }
    }
}
