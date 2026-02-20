namespace GeradorDeAmbiente.Configuration
{
    public static class DatabaseConfig
    {
        private static readonly Dictionary<string, string> _connections = new()
        {
            { "Local", "Host=localhost;Port=5432;Database=postgres;Username=postgres;Password=12345678A@" },
            { "test",   "XXX" },
            { "test2",   "xxxx" },
            { "hml",  "xxxx" }
        };

        public static string GetConnection(string environment)
        {
            return _connections[environment];
        }

        public static List<string> GetEnvironments()
        {
            return _connections.Keys.ToList();
        }
    }
}
