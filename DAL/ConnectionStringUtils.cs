using System.Configuration;

namespace DAL
{
    public static class ConnectionStringUtils
    {
        public static string GetConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["databaseUaiSeriesPeliculas"].ConnectionString;
        }

        public static string GetConnectionString(string connectionName)
        {
            return ConfigurationManager.ConnectionStrings[connectionName].ConnectionString;
        }
    }
}
