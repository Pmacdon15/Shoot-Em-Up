using System.Configuration;

namespace Shoot_Em_Up
{
    internal static class Database
    {
        // Name of the environment variable that holds the top scores connection string.
        public const string ConnectionStringEnvVar = "SHOOT_EM_UP_CONNECTION_STRING";

        private const string ConnectionStringName = "Shoot_Em_Up.Properties.Settings.connectionString";

        /// <summary>
        /// Returns the connection string for the top scores database, read from the
        /// SHOOT_EM_UP_CONNECTION_STRING environment variable, or from App.config if it
        /// has been filled in locally. Returns null when none is configured, so the
        /// game still runs without the online scoreboard.
        /// </summary>
        public static string? GetConnectionString()
        {
            string? fromEnv = Environment.GetEnvironmentVariable(ConnectionStringEnvVar);
            if (!string.IsNullOrWhiteSpace(fromEnv))
            {
                return fromEnv;
            }

            string? fromConfig = ConfigurationManager.ConnectionStrings[ConnectionStringName]?.ConnectionString;
            return string.IsNullOrWhiteSpace(fromConfig) ? null : fromConfig;
        }
    }
}
